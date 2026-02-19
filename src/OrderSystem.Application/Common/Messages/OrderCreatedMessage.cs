namespace OrderSystem.Application.Common.Messages;

public class OrderCreatedMessage
{
    public int OrderId { get; set; }
    public decimal TotalAmount { get; set; }
}
