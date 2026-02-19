using MassTransit;
using MediatR;
using OrderSystem.Application.Common.Messages;
using OrderSystem.Application.Features.Orders.Commands;

namespace OrderSystem.API.Workers;

public class OrderPaymentProcessedConsumer : IConsumer<PaymentProcessedMessage>
{
    private readonly ISender _mediator;
    private readonly ILogger<OrderPaymentProcessedConsumer> _logger;

    public OrderPaymentProcessedConsumer(ISender mediator, ILogger<OrderPaymentProcessedConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentProcessedMessage> context)
    {
        _logger.LogInformation("Processing payment result for OrderId: {OrderId}. Success: {Success}", 
            context.Message.OrderId, context.Message.IsSuccess);

        var command = new UpdateOrderPaymentStatusCommand
        {
            OrderId = context.Message.OrderId,
            IsSuccess = context.Message.IsSuccess
        };

        await _mediator.Send(command);
    }
}
