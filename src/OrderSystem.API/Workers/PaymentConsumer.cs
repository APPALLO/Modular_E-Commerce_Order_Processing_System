using MassTransit;
using OrderSystem.Application.Common.Messages;

namespace OrderSystem.API.Workers;

public class PaymentConsumer : IConsumer<OrderCreatedMessage>
{
    private readonly ILogger<PaymentConsumer> _logger;

    public PaymentConsumer(ILogger<PaymentConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreatedMessage> context)
    {
        _logger.LogInformation("PaymentConsumer: Processing payment for OrderId: {OrderId}, Amount: {Amount}", 
            context.Message.OrderId, context.Message.TotalAmount);

        // Simulate payment processing
        await Task.Delay(2000);

        var isSuccess = true; // Simulate success
        
        // Randomly fail
        if (new Random().Next(0, 10) == 0)
        {
            isSuccess = false;
        }

        var resultMessage = new PaymentProcessedMessage
        {
            OrderId = context.Message.OrderId,
            IsSuccess = isSuccess
        };

        await context.Publish(resultMessage);
        
        _logger.LogInformation("PaymentConsumer: Payment processed. Result: {Success}", isSuccess);
    }
}
