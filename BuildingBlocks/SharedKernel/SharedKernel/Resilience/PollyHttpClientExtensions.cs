using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;

namespace SharedKernel.Resilience;

public static class PollyHttpClientExtensions
{
  public static IHttpClientBuilder AddDefaultRetryPolicy(this IHttpClientBuilder builder)
  {
    return builder.AddPolicyHandler(HttpPolicyExtensions
      .HandleTransientHttpError()
      .OrResult(r => r.StatusCode is HttpStatusCode.TooManyRequests)
      .WaitAndRetryAsync(5, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))));
  }
}
