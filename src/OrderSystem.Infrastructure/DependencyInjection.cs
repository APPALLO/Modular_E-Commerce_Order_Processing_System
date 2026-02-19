using System.Text;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OrderSystem.Application.Common.Interfaces;
using OrderSystem.Infrastructure.Persistence;
using OrderSystem.Infrastructure.Services;
using StackExchange.Redis;

namespace OrderSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, Action<IBusRegistrationConfigurator>? configureMassTransit = null)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddScoped<IDomainEventService, DomainEventService>();

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<IMessagePublisher, RabbitMqPublisher>();

        // Redis Configuration
        services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis") ?? "localhost"));

        // MassTransit Configuration
        services.AddMassTransit(x =>
        {
            configureMassTransit?.Invoke(x);

            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitMqConnectionString = configuration.GetConnectionString("RabbitMq");

                if (!string.IsNullOrEmpty(rabbitMqConnectionString) && Uri.TryCreate(rabbitMqConnectionString, UriKind.Absolute, out var uri))
                {
                    cfg.Host(uri);
                }
                else
                {
                    cfg.Host(rabbitMqConnectionString ?? "localhost", "/", h =>
                    {
                        h.Username("guest");
                        h.Password("guest");
                    });
                }
                
                cfg.ConfigureEndpoints(context);
            });
        });

        // Authentication Configuration
        services.AddAuthentication(defaultScheme: JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidAudience = configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]!))
                };
            });

        return services;
    }
}
