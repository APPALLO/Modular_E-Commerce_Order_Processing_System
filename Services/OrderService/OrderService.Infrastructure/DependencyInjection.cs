using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Abstractions;
using OrderService.Infrastructure.Messaging;
using OrderService.Infrastructure.Messaging.Consumers;
using OrderService.Infrastructure.Persistence;
using SharedKernel.Caching;

namespace OrderService.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddDbContext<OrderDbContext>(options =>
      options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

    services.AddScoped<IOrderDbContext>(sp => sp.GetRequiredService<OrderDbContext>());
    services.AddScoped<IMessagePublisher, MassTransitMessagePublisher>();

    services.AddRedisCache(configuration);

    services.AddMassTransit(x =>
    {
      x.AddConsumer<StockReservedConsumer>();
      x.AddConsumer<StockReservationFailedConsumer>();
      x.AddConsumer<PaymentSucceededConsumer>();
      x.AddConsumer<PaymentFailedConsumer>();
      x.AddConsumer<StockReleasedConsumer>();

      x.SetKebabCaseEndpointNameFormatter();

      x.UsingRabbitMq((context, cfg) =>
      {
        cfg.Host(configuration.GetSection("RabbitMQ")["Host"] ?? "rabbitmq", h =>
        {
          h.Username(configuration.GetSection("RabbitMQ")["Username"] ?? "guest");
          h.Password(configuration.GetSection("RabbitMQ")["Password"] ?? "guest");
        });

        cfg.UseMessageRetry(r => r.Exponential(5, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(5)));

        cfg.ReceiveEndpoint("order-service-stock-reserved", e =>
        {
          e.SetQueueArgument("x-dead-letter-exchange", "dlx");
          e.SetQueueArgument("x-dead-letter-routing-key", "dead-letter");
          e.ConfigureConsumer<StockReservedConsumer>(context);
        });

        cfg.ReceiveEndpoint("order-service-stock-reservation-failed", e =>
        {
          e.SetQueueArgument("x-dead-letter-exchange", "dlx");
          e.SetQueueArgument("x-dead-letter-routing-key", "dead-letter");
          e.ConfigureConsumer<StockReservationFailedConsumer>(context);
        });

        cfg.ReceiveEndpoint("order-service-payment-succeeded", e =>
        {
          e.SetQueueArgument("x-dead-letter-exchange", "dlx");
          e.SetQueueArgument("x-dead-letter-routing-key", "dead-letter");
          e.ConfigureConsumer<PaymentSucceededConsumer>(context);
        });

        cfg.ReceiveEndpoint("order-service-payment-failed", e =>
        {
          e.SetQueueArgument("x-dead-letter-exchange", "dlx");
          e.SetQueueArgument("x-dead-letter-routing-key", "dead-letter");
          e.ConfigureConsumer<PaymentFailedConsumer>(context);
        });

        cfg.ReceiveEndpoint("order-service-stock-released", e =>
        {
          e.SetQueueArgument("x-dead-letter-exchange", "dlx");
          e.SetQueueArgument("x-dead-letter-routing-key", "dead-letter");
          e.ConfigureConsumer<StockReleasedConsumer>(context);
        });
      });
    });

    return services;
  }
}
