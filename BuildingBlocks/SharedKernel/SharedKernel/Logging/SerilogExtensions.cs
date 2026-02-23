using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using SharedKernel.Correlation;

namespace SharedKernel.Logging;

public static class SerilogExtensions
{
  public static WebApplicationBuilder AddSharedSerilog(this WebApplicationBuilder builder)
  {
    builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    {
      var accessor = services.GetRequiredService<ICorrelationContextAccessor>();

      loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Service", context.HostingEnvironment.ApplicationName)
        .Enrich.With(new CorrelationIdEnricher(accessor))
        .MinimumLevel.Override("Microsoft", LogEventLevel.Information);
    });

    return builder;
  }
}
