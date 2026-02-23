using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace SharedKernel.Messaging;

public static class Idempotency
{
  public static async Task<bool> TryBeginMessageAsync(this ConsumeContext context, IInboxDbContext inboxDbContext, string consumerName, CancellationToken cancellationToken)
  {
    var messageId = context.MessageId ?? context.CorrelationId;
    if (!messageId.HasValue)
    {
      return true;
    }

    var alreadyProcessed = await inboxDbContext.InboxMessages.AnyAsync(x => x.Id == messageId.Value, cancellationToken);
    if (alreadyProcessed)
    {
      return false;
    }

    inboxDbContext.InboxMessages.Add(new InboxMessage
    {
      Id = messageId.Value,
      Consumer = consumerName,
      ReceivedUtc = DateTime.UtcNow
    });

    await inboxDbContext.SaveChangesAsync(cancellationToken);
    return true;
  }
}
