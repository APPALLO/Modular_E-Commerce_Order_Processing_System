using MediatR;
using Microsoft.Extensions.Logging;
using OrderSystem.Application.Common.Interfaces;
using OrderSystem.Application.Common.Messages;
using OrderSystem.Domain.Events;

namespace OrderSystem.Application.Features.Orders.EventHandlers;

public class OrderCreatedEventHandler : INotificationHandler<OrderCreatedEvent>
{
    private readonly ILogger<OrderCreatedEventHandler> _logger;
    private readonly IMessagePublisher _messagePublisher;

    public OrderCreatedEventHandler(ILogger<OrderCreatedEventHandler> logger, IMessagePublisher messagePublisher)
    {
        _logger = logger;
        _messagePublisher = messagePublisher;
    }

    public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Domain Event: {DomainEvent}", notification.GetType().Name);

        var message = new OrderCreatedMessage
        {
            OrderId = notification.Order.Id,
            TotalAmount = notification.Order.TotalAmount
        };

        await _messagePublisher.PublishAsync(message, cancellationToken);
        
        _logger.LogInformation("Published OrderCreatedMessage for OrderId: {OrderId}", notification.Order.Id);
    }
}
