using Microsoft.EntityFrameworkCore;

namespace SharedKernel.Messaging;

public sealed class InboxMessage
{
  public Guid Id { get; set; }
  public DateTime ReceivedUtc { get; set; }
  public string Consumer { get; set; } = null!;
}

public interface IInboxDbContext
{
  DbSet<InboxMessage> InboxMessages { get; }
  Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
