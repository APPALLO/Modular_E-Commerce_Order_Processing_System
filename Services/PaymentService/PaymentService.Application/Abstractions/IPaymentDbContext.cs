using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Payments;
using SharedKernel.Messaging;

namespace PaymentService.Application.Abstractions;

public interface IPaymentDbContext : IInboxDbContext
{
  DbSet<PaymentTransaction> PaymentTransactions { get; }
}
