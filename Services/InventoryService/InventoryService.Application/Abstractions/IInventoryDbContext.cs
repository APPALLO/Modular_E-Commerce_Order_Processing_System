using InventoryService.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Messaging;

namespace InventoryService.Application.Abstractions;

public interface IInventoryDbContext : IInboxDbContext
{
  DbSet<InventoryItem> InventoryItems { get; }
}
