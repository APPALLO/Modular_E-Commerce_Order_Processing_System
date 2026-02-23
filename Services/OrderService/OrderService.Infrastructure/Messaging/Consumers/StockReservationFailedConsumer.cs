using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Orders;
using OrderService.Infrastructure.Persistence;
using SharedKernel.Messaging;

namespace OrderService.Infrastructure.Messaging.Consumers;

public sealed class StockReservationFailedConsumer : IConsumer<StockReservationFailedEvent>
{
  private readonly OrderDbContext _dbContext;

  public StockReservationFailedConsumer(OrderDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  public async Task Consume(ConsumeContext<StockReservationFailedEvent> context)
  {
    if (!await context.TryBeginMessageAsync(_dbContext, nameof(StockReservationFailedConsumer), context.CancellationToken))
    {
      return;
    }

    var order = await _dbContext.Orders.SingleOrDefaultAsync(x => x.Id == context.Message.OrderId, context.CancellationToken);
    if (order is null || order.Status is OrderStatus.Cancelled or OrderStatus.Completed)
    {
      return;
    }

    order.Status = OrderStatus.Cancelled;
    order.UpdatedUtc = DateTime.UtcNow;
    await _dbContext.SaveChangesAsync(context.CancellationToken);
  }
}
