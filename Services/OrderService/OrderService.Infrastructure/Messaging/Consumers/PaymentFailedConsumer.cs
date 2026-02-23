using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Orders;
using OrderService.Infrastructure.Persistence;
using SharedKernel.Messaging;

namespace OrderService.Infrastructure.Messaging.Consumers;

public sealed class PaymentFailedConsumer : IConsumer<PaymentFailedEvent>
{
  private readonly OrderDbContext _dbContext;
  private readonly IPublishEndpoint _publishEndpoint;

  public PaymentFailedConsumer(OrderDbContext dbContext, IPublishEndpoint publishEndpoint)
  {
    _dbContext = dbContext;
    _publishEndpoint = publishEndpoint;
  }

  public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
  {
    if (!await context.TryBeginMessageAsync(_dbContext, nameof(PaymentFailedConsumer), context.CancellationToken))
    {
      return;
    }

    var order = await _dbContext.Orders.Include(x => x.Items)
      .SingleOrDefaultAsync(x => x.Id == context.Message.OrderId, context.CancellationToken);

    if (order is null || order.Status is OrderStatus.Cancelled or OrderStatus.Completed)
    {
      return;
    }

    order.Status = OrderStatus.Cancelled;
    order.UpdatedUtc = DateTime.UtcNow;
    await _dbContext.SaveChangesAsync(context.CancellationToken);

    var items = order.Items.Select(i => new StockItem(i.ProductId, i.Quantity)).ToList();

    await _publishEndpoint.Publish(new ReleaseStockRequestedEvent(
      MessageId: Guid.NewGuid(),
      CorrelationId: context.CorrelationId ?? Guid.NewGuid(),
      OccurredUtc: DateTime.UtcNow,
      OrderId: order.Id,
      Items: items
    ), x => x.CorrelationId = context.CorrelationId, context.CancellationToken);
  }
}
