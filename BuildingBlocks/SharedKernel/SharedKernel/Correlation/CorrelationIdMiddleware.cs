using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace SharedKernel.Correlation;

public sealed class CorrelationIdMiddleware
{
  public const string HeaderName = "X-Correlation-ID";

  private readonly RequestDelegate _next;

  public CorrelationIdMiddleware(RequestDelegate next)
  {
    _next = next;
  }

  public async Task Invoke(HttpContext context, ICorrelationContextAccessor accessor)
  {
    var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var headerValue) && !string.IsNullOrWhiteSpace(headerValue)
      ? headerValue.ToString()
      : Guid.NewGuid().ToString("N");

    accessor.Set(correlationId);

    context.TraceIdentifier = correlationId;
    context.Response.Headers[HeaderName] = correlationId;

    await _next(context);
  }
}

public static class CorrelationIdExtensions
{
  public static IServiceCollection AddCorrelationId(this IServiceCollection services)
  {
    return services.AddSingleton<ICorrelationContextAccessor, CorrelationContextAccessor>();
  }

  public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder app)
  {
    return app.UseMiddleware<CorrelationIdMiddleware>();
  }
}
