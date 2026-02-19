using System.ComponentModel.DataAnnotations;
using OrderSystem.Domain.Common;
using OrderSystem.Domain.ValueObjects;

namespace OrderSystem.Domain.Entities;

public class Product : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Money Price { get; private set; }
    public int StockQuantity { get; private set; }
    
    [Timestamp]
    public byte[] RowVersion { get; set; }

    public Product(string name, string description, Money price, int stockQuantity)
    {
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
    }

    public void UpdateStock(int quantity)
    {
        StockQuantity += quantity;
    }

    public void DecreaseStock(int quantity)
    {
        if (StockQuantity < quantity)
            throw new InvalidOperationException("Insufficient stock.");
        
        StockQuantity -= quantity;
    }
}
