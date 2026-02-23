using AuthService.Application.Abstractions;
using AuthService.Domain.Users;
using AuthService.Infrastructure.Persistence;
using AuthService.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Caching;

namespace AuthService.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddDbContext<AuthDbContext>(options =>
      options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

    services.AddScoped<IAuthDbContext>(sp => sp.GetRequiredService<AuthDbContext>());
    services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

    services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
    services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

    services.AddRedisCache(configuration);

    return services;
  }
}
