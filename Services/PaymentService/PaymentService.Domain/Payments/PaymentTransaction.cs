namespace PaymentService.Domain.Payments;

public enum PaymentStatus
{
  Pending = 0,
  Succeeded = 1,
  Failed = 2
}

public sealed class PaymentTransaction
{
  public Guid Id { get; set; }
  public Guid OrderId { get; set; }
  public Guid CustomerId { get; set; }
  public decimal Amount { get; set; }
  public PaymentStatus Status { get; set; }
  public string? FailureReason { get; set; }
  public string? PaymentReference { get; set; }
  public DateTime CreatedUtc { get; set; }
  public DateTime? UpdatedUtc { get; set; }
}
