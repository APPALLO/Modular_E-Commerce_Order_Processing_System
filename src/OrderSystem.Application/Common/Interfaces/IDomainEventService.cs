using OrderSystem.Domain.Common;

namespace OrderSystem.Application.Common.Interfaces;

public interface IDomainEventService
{
    Task Publish(BaseEvent domainEvent);
}
