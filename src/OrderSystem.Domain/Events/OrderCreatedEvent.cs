using OrderSystem.Domain.Common;
using OrderSystem.Domain.Entities;

namespace OrderSystem.Domain.Events;

public class OrderCreatedEvent : BaseEvent
{
    public Order Order { get; }

    public OrderCreatedEvent(Order order)
    {
        Order = order;
    }
}
