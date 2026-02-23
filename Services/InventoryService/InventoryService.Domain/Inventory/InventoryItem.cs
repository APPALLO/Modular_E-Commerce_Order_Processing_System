namespace InventoryService.Domain.Inventory;

public sealed class InventoryItem
{
  public Guid ProductId { get; set; }
  public int AvailableQuantity { get; set; }
  public int ReservedQuantity { get; set; }
  public DateTime UpdatedUtc { get; set; }
}
