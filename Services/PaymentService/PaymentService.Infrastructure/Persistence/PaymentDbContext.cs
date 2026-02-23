using Microsoft.EntityFrameworkCore;
using PaymentService.Application.Abstractions;
using PaymentService.Domain.Payments;
using SharedKernel.Messaging;

namespace PaymentService.Infrastructure.Persistence;

public sealed class PaymentDbContext : DbContext, IPaymentDbContext
{
  public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
  {
  }

  public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
  public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<PaymentTransaction>(b =>
    {
      b.HasKey(x => x.Id);
      b.Property(x => x.Amount).HasPrecision(18, 2);
      b.Property(x => x.Status).HasConversion<int>();
      b.HasIndex(x => x.OrderId).IsUnique();
      b.Property(x => x.PaymentReference).HasMaxLength(128);
      b.Property(x => x.FailureReason).HasMaxLength(512);
    });

    modelBuilder.Entity<InboxMessage>(b =>
    {
      b.HasKey(x => x.Id);
      b.Property(x => x.Consumer).HasMaxLength(256);
      b.HasIndex(x => x.Id).IsUnique();
    });
  }
}
