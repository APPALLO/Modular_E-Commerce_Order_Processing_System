using OrderSystem.Domain.Common;
using OrderSystem.Domain.Enums;
using OrderSystem.Domain.Events;
using OrderSystem.Domain.ValueObjects;

namespace OrderSystem.Domain.Entities;

public class Order : AuditableEntity, IAggregateRoot
{
    public int UserId { get; private set; }
    public Address ShippingAddress { get; private set; }
    public OrderStatus Status { get; private set; }
    
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public decimal TotalAmount => _items.Sum(i => i.UnitPrice.Amount * i.Quantity);

    public Order() { } // EF Core için

    public Order(int userId, Address shippingAddress, List<OrderItem> items)
    {
        UserId = userId;
        ShippingAddress = shippingAddress;
        _items = items;
        Status = OrderStatus.Pending;

        AddDomainEvent(new OrderCreatedEvent(this));
    }

    public void MarkAsPaymentRequested()
    {
        Status = OrderStatus.PaymentRequested;
    }

    public void MarkAsPaid()
    {
        Status = OrderStatus.Paid;
    }
    
    public void MarkAsPaymentFailed()
    {
        Status = OrderStatus.PaymentFailed;
    }

    public void CancelOrder()
    {
        Status = OrderStatus.Cancelled;
    }
}
