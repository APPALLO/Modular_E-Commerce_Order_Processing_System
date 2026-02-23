using System.Diagnostics;

namespace SharedKernel.Correlation;

public interface ICorrelationContextAccessor
{
  string CorrelationId { get; }
  void Set(string correlationId);
}

public sealed class CorrelationContextAccessor : ICorrelationContextAccessor
{
  private static readonly AsyncLocal<string?> Current = new();

  public string CorrelationId => Current.Value ?? Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N");

  public void Set(string correlationId)
  {
    Current.Value = correlationId;
  }
}
