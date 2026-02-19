namespace OrderSystem.Domain.Enums;

public enum OrderStatus
{
    Pending,
    PaymentRequested,
    PaymentFailed,
    Paid,
    Shipped,
    Cancelled
}
