using Serilog.Core;
using Serilog.Events;
using SharedKernel.Correlation;

namespace SharedKernel.Logging;

public sealed class CorrelationIdEnricher : ILogEventEnricher
{
  private readonly ICorrelationContextAccessor _accessor;

  public CorrelationIdEnricher(ICorrelationContextAccessor accessor)
  {
    _accessor = accessor;
  }

  public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
  {
    var correlationId = _accessor.CorrelationId;
    if (string.IsNullOrWhiteSpace(correlationId))
    {
      return;
    }

    logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("CorrelationId", correlationId));
  }
}
