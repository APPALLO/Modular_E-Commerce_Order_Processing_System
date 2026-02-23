using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Orders;
using OrderService.Infrastructure.Persistence;
using SharedKernel.Messaging;

namespace OrderService.Infrastructure.Messaging.Consumers;

public sealed class StockReservedConsumer : IConsumer<StockReservedEvent>
{
  private readonly OrderDbContext _dbContext;
  private readonly IPublishEndpoint _publishEndpoint;

  public StockReservedConsumer(OrderDbContext dbContext, IPublishEndpoint publishEndpoint)
  {
    _dbContext = dbContext;
    _publishEndpoint = publishEndpoint;
  }

  public async Task Consume(ConsumeContext<StockReservedEvent> context)
  {
    if (!await context.TryBeginMessageAsync(_dbContext, nameof(StockReservedConsumer), context.CancellationToken))
    {
      return;
    }

    var order = await _dbContext.Orders.SingleOrDefaultAsync(x => x.Id == context.Message.OrderId, context.CancellationToken);
    if (order is null || order.Status is OrderStatus.Cancelled or OrderStatus.Completed)
    {
      return;
    }

    order.Status = OrderStatus.PaymentRequested;
    order.UpdatedUtc = DateTime.UtcNow;
    await _dbContext.SaveChangesAsync(context.CancellationToken);

    await _publishEndpoint.Publish(new PaymentRequestedEvent(
      MessageId: Guid.NewGuid(),
      CorrelationId: context.CorrelationId ?? Guid.NewGuid(),
      OccurredUtc: DateTime.UtcNow,
      OrderId: order.Id,
      CustomerId: order.CustomerId,
      Amount: order.TotalAmount
    ), x => x.CorrelationId = context.CorrelationId, context.CancellationToken);
  }
}
