using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace PaymentService.Application;

public static class DependencyInjection
{
  public static IServiceCollection AddApplication(this IServiceCollection services)
  {
    services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<ApplicationMarker>());
    return services;
  }
}
