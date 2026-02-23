using InventoryService.Application.Abstractions;
using InventoryService.Infrastructure.Messaging.Consumers;
using InventoryService.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Caching;

namespace InventoryService.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddDbContext<InventoryDbContext>(options =>
      options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

    services.AddScoped<IInventoryDbContext>(sp => sp.GetRequiredService<InventoryDbContext>());

    services.AddRedisCache(configuration);

    services.AddMassTransit(x =>
    {
      x.AddConsumer<StockReserveRequestedConsumer>();
      x.AddConsumer<ReleaseStockRequestedConsumer>();

      x.SetKebabCaseEndpointNameFormatter();

      x.UsingRabbitMq((context, cfg) =>
      {
        cfg.Host(configuration.GetSection("RabbitMQ")["Host"] ?? "rabbitmq", h =>
        {
          h.Username(configuration.GetSection("RabbitMQ")["Username"] ?? "guest");
          h.Password(configuration.GetSection("RabbitMQ")["Password"] ?? "guest");
        });

        cfg.UseMessageRetry(r => r.Exponential(5, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(5)));

        cfg.ReceiveEndpoint("inventory-service-stock-reserve-requested", e =>
        {
          e.SetQueueArgument("x-dead-letter-exchange", "dlx");
          e.SetQueueArgument("x-dead-letter-routing-key", "dead-letter");
          e.ConfigureConsumer<StockReserveRequestedConsumer>(context);
        });

        cfg.ReceiveEndpoint("inventory-service-release-stock-requested", e =>
        {
          e.SetQueueArgument("x-dead-letter-exchange", "dlx");
          e.SetQueueArgument("x-dead-letter-routing-key", "dead-letter");
          e.ConfigureConsumer<ReleaseStockRequestedConsumer>(context);
        });
      });
    });

    return services;
  }
}
