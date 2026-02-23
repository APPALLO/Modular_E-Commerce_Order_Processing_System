using Contracts;
using InventoryService.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Messaging;

namespace InventoryService.Infrastructure.Messaging.Consumers;

public sealed class ReleaseStockRequestedConsumer : IConsumer<ReleaseStockRequestedEvent>
{
  private readonly InventoryDbContext _dbContext;
  private readonly IPublishEndpoint _publishEndpoint;

  public ReleaseStockRequestedConsumer(InventoryDbContext dbContext, IPublishEndpoint publishEndpoint)
  {
    _dbContext = dbContext;
    _publishEndpoint = publishEndpoint;
  }

  public async Task Consume(ConsumeContext<ReleaseStockRequestedEvent> context)
  {
    if (!await context.TryBeginMessageAsync(_dbContext, nameof(ReleaseStockRequestedConsumer), context.CancellationToken))
    {
      return;
    }

    await using var tx = await _dbContext.Database.BeginTransactionAsync(context.CancellationToken);

    var productIds = context.Message.Items.Select(i => i.ProductId).Distinct().ToList();
    var inventoryItems = await _dbContext.InventoryItems
      .Where(x => productIds.Contains(x.ProductId))
      .ToDictionaryAsync(x => x.ProductId, context.CancellationToken);

    foreach (var item in context.Message.Items)
    {
      if (!inventoryItems.TryGetValue(item.ProductId, out var inventory))
      {
        continue;
      }

      var releaseQty = Math.Min(item.Quantity, inventory.ReservedQuantity);
      inventory.ReservedQuantity -= releaseQty;
      inventory.AvailableQuantity += releaseQty;
      inventory.UpdatedUtc = DateTime.UtcNow;
    }

    await _dbContext.SaveChangesAsync(context.CancellationToken);
    await tx.CommitAsync(context.CancellationToken);

    await _publishEndpoint.Publish(new StockReleasedEvent(
      MessageId: Guid.NewGuid(),
      CorrelationId: context.CorrelationId ?? Guid.NewGuid(),
      OccurredUtc: DateTime.UtcNow,
      OrderId: context.Message.OrderId
    ), x => x.CorrelationId = context.CorrelationId, context.CancellationToken);
  }
}
