using Contracts;
using InventoryService.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Messaging;

namespace InventoryService.Infrastructure.Messaging.Consumers;

public sealed class StockReserveRequestedConsumer : IConsumer<StockReserveRequestedEvent>
{
  private readonly InventoryDbContext _dbContext;
  private readonly IPublishEndpoint _publishEndpoint;

  public StockReserveRequestedConsumer(InventoryDbContext dbContext, IPublishEndpoint publishEndpoint)
  {
    _dbContext = dbContext;
    _publishEndpoint = publishEndpoint;
  }

  public async Task Consume(ConsumeContext<StockReserveRequestedEvent> context)
  {
    if (!await context.TryBeginMessageAsync(_dbContext, nameof(StockReserveRequestedConsumer), context.CancellationToken))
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
        await PublishFailedAsync(context, $"Product {item.ProductId} not found.");
        return;
      }

      if (inventory.AvailableQuantity < item.Quantity)
      {
        await PublishFailedAsync(context, $"Insufficient stock for product {item.ProductId}.");
        return;
      }
    }

    foreach (var item in context.Message.Items)
    {
      var inventory = inventoryItems[item.ProductId];
      inventory.AvailableQuantity -= item.Quantity;
      inventory.ReservedQuantity += item.Quantity;
      inventory.UpdatedUtc = DateTime.UtcNow;
    }

    await _dbContext.SaveChangesAsync(context.CancellationToken);
    await tx.CommitAsync(context.CancellationToken);

    await _publishEndpoint.Publish(new StockReservedEvent(
      MessageId: Guid.NewGuid(),
      CorrelationId: context.CorrelationId ?? Guid.NewGuid(),
      OccurredUtc: DateTime.UtcNow,
      OrderId: context.Message.OrderId
    ), x => x.CorrelationId = context.CorrelationId, context.CancellationToken);
  }

  private Task PublishFailedAsync(ConsumeContext<StockReserveRequestedEvent> context, string reason)
  {
    return _publishEndpoint.Publish(new StockReservationFailedEvent(
      MessageId: Guid.NewGuid(),
      CorrelationId: context.CorrelationId ?? Guid.NewGuid(),
      OccurredUtc: DateTime.UtcNow,
      OrderId: context.Message.OrderId,
      Reason: reason
    ), x => x.CorrelationId = context.CorrelationId, context.CancellationToken);
  }
}
