using Contracts;
using MediatR;
using OrderService.Application.Abstractions;
using OrderService.Domain.Orders;
using SharedKernel.Correlation;

namespace OrderService.Application.Orders.Commands;

public sealed record CreateOrderCommand(Guid CustomerId, IReadOnlyList<CreateOrderItem> Items) : IRequest<Guid>;

public sealed record CreateOrderItem(Guid ProductId, int Quantity, decimal UnitPrice);

public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
  private readonly IOrderDbContext _dbContext;
  private readonly IMessagePublisher _publisher;
  private readonly ICorrelationContextAccessor _correlation;

  public CreateOrderCommandHandler(IOrderDbContext dbContext, IMessagePublisher publisher, ICorrelationContextAccessor correlation)
  {
    _dbContext = dbContext;
    _publisher = publisher;
    _correlation = correlation;
  }

  public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
  {
    if (request.Items is null || request.Items.Count == 0)
    {
      throw new ArgumentException("Order must contain at least one item.");
    }

    var orderId = Guid.NewGuid();
    var order = new Order
    {
      Id = orderId,
      CustomerId = request.CustomerId,
      Status = OrderStatus.Pending,
      CreatedUtc = DateTime.UtcNow,
      TotalAmount = request.Items.Sum(i => i.UnitPrice * i.Quantity)
    };

    order.Items = request.Items.Select(i => new OrderItem
    {
      Id = Guid.NewGuid(),
      OrderId = orderId,
      ProductId = i.ProductId,
      Quantity = i.Quantity,
      UnitPrice = i.UnitPrice
    }).ToList();

    _dbContext.Orders.Add(order);
    await _dbContext.SaveChangesAsync(cancellationToken);

    var correlationId = Guid.TryParse(_correlation.CorrelationId, out var parsed) ? parsed : Guid.NewGuid();

    await _publisher.PublishAsync(new OrderCreatedEvent(
      MessageId: Guid.NewGuid(),
      CorrelationId: correlationId,
      OccurredUtc: DateTime.UtcNow,
      OrderId: orderId,
      CustomerId: request.CustomerId,
      TotalAmount: order.TotalAmount
    ), cancellationToken);

    await _publisher.PublishAsync(new StockReserveRequestedEvent(
      MessageId: Guid.NewGuid(),
      CorrelationId: correlationId,
      OccurredUtc: DateTime.UtcNow,
      OrderId: orderId,
      Items: request.Items.Select(i => new StockItem(i.ProductId, i.Quantity)).ToList()
    ), cancellationToken);

    return orderId;
  }
}
