namespace OrderSystem.Application.Common.Messages;

public class PaymentProcessedMessage
{
    public int OrderId { get; set; }
    public bool IsSuccess { get; set; }
}
