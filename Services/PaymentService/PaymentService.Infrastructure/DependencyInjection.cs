using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentService.Application.Abstractions;
using PaymentService.Infrastructure.Messaging.Consumers;
using PaymentService.Infrastructure.Persistence;
using SharedKernel.Caching;

namespace PaymentService.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddDbContext<PaymentDbContext>(options =>
      options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

    services.AddScoped<IPaymentDbContext>(sp => sp.GetRequiredService<PaymentDbContext>());

    services.AddRedisCache(configuration);

    services.AddMassTransit(x =>
    {
      x.AddConsumer<PaymentRequestedConsumer>();

      x.SetKebabCaseEndpointNameFormatter();

      x.UsingRabbitMq((context, cfg) =>
      {
        cfg.Host(configuration.GetSection("RabbitMQ")["Host"] ?? "rabbitmq", h =>
        {
          h.Username(configuration.GetSection("RabbitMQ")["Username"] ?? "guest");
          h.Password(configuration.GetSection("RabbitMQ")["Password"] ?? "guest");
        });

        cfg.UseMessageRetry(r => r.Exponential(5, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(5)));

        cfg.ReceiveEndpoint("payment-service-payment-requested", e =>
        {
          e.SetQueueArgument("x-dead-letter-exchange", "dlx");
          e.SetQueueArgument("x-dead-letter-routing-key", "dead-letter");
          e.ConfigureConsumer<PaymentRequestedConsumer>(context);
        });
      });
    });

    return services;
  }
}
