using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Orders;
using OrderService.Infrastructure.Persistence;
using SharedKernel.Messaging;

namespace OrderService.Infrastructure.Messaging.Consumers;

public sealed class StockReleasedConsumer : IConsumer<StockReleasedEvent>
{
  private readonly OrderDbContext _dbContext;

  public StockReleasedConsumer(OrderDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  public async Task Consume(ConsumeContext<StockReleasedEvent> context)
  {
    if (!await context.TryBeginMessageAsync(_dbContext, nameof(StockReleasedConsumer), context.CancellationToken))
    {
      return;
    }

    var order = await _dbContext.Orders.SingleOrDefaultAsync(x => x.Id == context.Message.OrderId, context.CancellationToken);
    if (order is null)
    {
      return;
    }

    order.Status = OrderStatus.Cancelled;
    order.UpdatedUtc = DateTime.UtcNow;
    await _dbContext.SaveChangesAsync(context.CancellationToken);
  }
}
