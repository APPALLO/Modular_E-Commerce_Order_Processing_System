using MediatR;

namespace OrderSystem.Domain.Common;

public abstract class BaseEvent : INotification
{
    public bool IsPublished { get; set; } = false;
}
