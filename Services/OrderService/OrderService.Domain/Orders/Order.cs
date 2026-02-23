namespace OrderService.Domain.Orders;

public sealed class Order
{
  public Guid Id { get; set; }
  public Guid CustomerId { get; set; }
  public decimal TotalAmount { get; set; }
  public OrderStatus Status { get; set; }
  public DateTime CreatedUtc { get; set; }
  public DateTime? UpdatedUtc { get; set; }

  public List<OrderItem> Items { get; set; } = new();
}

public sealed class OrderItem
{
  public Guid Id { get; set; }
  public Guid OrderId { get; set; }
  public Guid ProductId { get; set; }
  public int Quantity { get; set; }
  public decimal UnitPrice { get; set; }
}
