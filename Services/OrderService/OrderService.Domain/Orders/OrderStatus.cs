namespace OrderService.Domain.Orders;

public enum OrderStatus
{
  Pending = 0,
  StockReserved = 1,
  PaymentRequested = 2,
  Completed = 3,
  Cancelled = 4
}
