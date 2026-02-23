using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Orders;
using OrderService.Infrastructure.Persistence;
using SharedKernel.Messaging;

namespace OrderService.Infrastructure.Messaging.Consumers;

public sealed class PaymentSucceededConsumer : IConsumer<PaymentSucceededEvent>
{
  private readonly OrderDbContext _dbContext;
  private readonly IPublishEndpoint _publishEndpoint;

  public PaymentSucceededConsumer(OrderDbContext dbContext, IPublishEndpoint publishEndpoint)
  {
    _dbContext = dbContext;
    _publishEndpoint = publishEndpoint;
  }

  public async Task Consume(ConsumeContext<PaymentSucceededEvent> context)
  {
    if (!await context.TryBeginMessageAsync(_dbContext, nameof(PaymentSucceededConsumer), context.CancellationToken))
    {
      return;
    }

    var order = await _dbContext.Orders.SingleOrDefaultAsync(x => x.Id == context.Message.OrderId, context.CancellationToken);
    if (order is null || order.Status is OrderStatus.Cancelled or OrderStatus.Completed)
    {
      return;
    }

    order.Status = OrderStatus.Completed;
    order.UpdatedUtc = DateTime.UtcNow;
    await _dbContext.SaveChangesAsync(context.CancellationToken);

    await _publishEndpoint.Publish(new OrderCompletedEvent(
      MessageId: Guid.NewGuid(),
      CorrelationId: context.CorrelationId ?? Guid.NewGuid(),
      OccurredUtc: DateTime.UtcNow,
      OrderId: order.Id
    ), x => x.CorrelationId = context.CorrelationId, context.CancellationToken);
  }
}
