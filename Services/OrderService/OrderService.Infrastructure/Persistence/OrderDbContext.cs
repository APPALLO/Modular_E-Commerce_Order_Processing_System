using Microsoft.EntityFrameworkCore;
using OrderService.Application.Abstractions;
using OrderService.Domain.Orders;
using SharedKernel.Messaging;

namespace OrderService.Infrastructure.Persistence;

public sealed class OrderDbContext : DbContext, IOrderDbContext
{
  public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
  {
  }

  public DbSet<Order> Orders => Set<Order>();
  public DbSet<OrderItem> OrderItems => Set<OrderItem>();
  public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Order>(b =>
    {
      b.HasKey(x => x.Id);
      b.Property(x => x.TotalAmount).HasPrecision(18, 2);
      b.Property(x => x.Status).HasConversion<int>();
      b.HasMany(x => x.Items).WithOne().HasForeignKey(i => i.OrderId);
    });

    modelBuilder.Entity<OrderItem>(b =>
    {
      b.HasKey(x => x.Id);
      b.Property(x => x.UnitPrice).HasPrecision(18, 2);
      b.HasIndex(x => new { x.OrderId, x.ProductId }).IsUnique(false);
    });

    modelBuilder.Entity<InboxMessage>(b =>
    {
      b.HasKey(x => x.Id);
      b.Property(x => x.Consumer).HasMaxLength(256);
      b.HasIndex(x => x.Id).IsUnique();
    });
  }
}
