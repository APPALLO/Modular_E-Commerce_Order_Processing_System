using OrderSystem.Domain.Common;
using OrderSystem.Domain.ValueObjects;

namespace OrderSystem.Domain.Entities;

public class OrderItem : AuditableEntity
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public Money UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public int OrderId { get; set; }

    public OrderItem(int productId, string productName, Money unitPrice, int quantity)
    {
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
