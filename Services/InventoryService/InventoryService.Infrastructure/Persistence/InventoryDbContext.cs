using InventoryService.Application.Abstractions;
using InventoryService.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Messaging;

namespace InventoryService.Infrastructure.Persistence;

public sealed class InventoryDbContext : DbContext, IInventoryDbContext
{
  public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
  {
  }

  public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
  public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<InventoryItem>(b =>
    {
      b.HasKey(x => x.ProductId);
      b.Property(x => x.UpdatedUtc);
    });

    modelBuilder.Entity<InboxMessage>(b =>
    {
      b.HasKey(x => x.Id);
      b.Property(x => x.Consumer).HasMaxLength(256);
      b.HasIndex(x => x.Id).IsUnique();
    });
  }
}
