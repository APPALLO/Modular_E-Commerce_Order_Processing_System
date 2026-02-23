using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Payments;
using PaymentService.Infrastructure.Persistence;
using SharedKernel.Messaging;

namespace PaymentService.Infrastructure.Messaging.Consumers;

public sealed class PaymentRequestedConsumer : IConsumer<PaymentRequestedEvent>
{
  private readonly PaymentDbContext _dbContext;
  private readonly IPublishEndpoint _publishEndpoint;

  public PaymentRequestedConsumer(PaymentDbContext dbContext, IPublishEndpoint publishEndpoint)
  {
    _dbContext = dbContext;
    _publishEndpoint = publishEndpoint;
  }

  public async Task Consume(ConsumeContext<PaymentRequestedEvent> context)
  {
    if (!await context.TryBeginMessageAsync(_dbContext, nameof(PaymentRequestedConsumer), context.CancellationToken))
    {
      return;
    }

    var existing = await _dbContext.PaymentTransactions.SingleOrDefaultAsync(x => x.OrderId == context.Message.OrderId, context.CancellationToken);
    if (existing is not null)
    {
      return;
    }

    var tx = new PaymentTransaction
    {
      Id = Guid.NewGuid(),
      OrderId = context.Message.OrderId,
      CustomerId = context.Message.CustomerId,
      Amount = context.Message.Amount,
      Status = PaymentStatus.Pending,
      CreatedUtc = DateTime.UtcNow
    };

    _dbContext.PaymentTransactions.Add(tx);
    await _dbContext.SaveChangesAsync(context.CancellationToken);

    if (context.Message.Amount <= 1000m)
    {
      tx.Status = PaymentStatus.Succeeded;
      tx.PaymentReference = $"PAY-{Guid.NewGuid():N}";
      tx.UpdatedUtc = DateTime.UtcNow;
      await _dbContext.SaveChangesAsync(context.CancellationToken);

      await _publishEndpoint.Publish(new PaymentSucceededEvent(
        MessageId: Guid.NewGuid(),
        CorrelationId: context.CorrelationId ?? Guid.NewGuid(),
        OccurredUtc: DateTime.UtcNow,
        OrderId: context.Message.OrderId,
        PaymentReference: tx.PaymentReference
      ), x => x.CorrelationId = context.CorrelationId, context.CancellationToken);
    }
    else
    {
      tx.Status = PaymentStatus.Failed;
      tx.FailureReason = "Payment provider declined the transaction.";
      tx.UpdatedUtc = DateTime.UtcNow;
      await _dbContext.SaveChangesAsync(context.CancellationToken);

      await _publishEndpoint.Publish(new PaymentFailedEvent(
        MessageId: Guid.NewGuid(),
        CorrelationId: context.CorrelationId ?? Guid.NewGuid(),
        OccurredUtc: DateTime.UtcNow,
        OrderId: context.Message.OrderId,
        Reason: tx.FailureReason
      ), x => x.CorrelationId = context.CorrelationId, context.CancellationToken);
    }
  }
}
