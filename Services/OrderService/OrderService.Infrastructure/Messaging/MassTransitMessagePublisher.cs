using MassTransit;
using OrderService.Application.Abstractions;
using SharedKernel.Correlation;

namespace OrderService.Infrastructure.Messaging;

public sealed class MassTransitMessagePublisher : IMessagePublisher
{
  private readonly IPublishEndpoint _publishEndpoint;
  private readonly ICorrelationContextAccessor _correlation;

  public MassTransitMessagePublisher(IPublishEndpoint publishEndpoint, ICorrelationContextAccessor correlation)
  {
    _publishEndpoint = publishEndpoint;
    _correlation = correlation;
  }

  public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
  {
    var correlationId = Guid.TryParse(_correlation.CorrelationId, out var parsed) ? parsed : Guid.NewGuid();
    return _publishEndpoint.Publish(message, context =>
    {
      context.CorrelationId = correlationId;
      context.Headers.Set(SharedKernel.Correlation.CorrelationIdMiddleware.HeaderName, _correlation.CorrelationId);
    }, cancellationToken);
  }
}
