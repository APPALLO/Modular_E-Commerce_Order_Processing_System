using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace SharedKernel.Caching;

public sealed class RedisCacheService : ICacheService
{
  private readonly IDatabase _db;

  public RedisCacheService(IConnectionMultiplexer connectionMultiplexer)
  {
    _db = connectionMultiplexer.GetDatabase();
  }

  public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
  {
    var value = await _db.StringGetAsync(key);
    if (!value.HasValue)
    {
      return default;
    }

    return System.Text.Json.JsonSerializer.Deserialize<T>(value.ToString(), CacheJson.Options);
  }

  public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default)
  {
    var payload = System.Text.Json.JsonSerializer.Serialize(value, CacheJson.Options);
    await _db.StringSetAsync(key, payload, ttl);
  }

  public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
  {
    return _db.KeyDeleteAsync(key);
  }
}

public static class RedisCacheExtensions
{
  public static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration configuration)
  {
    var redisConnectionString = configuration.GetConnectionString("Redis");
    if (string.IsNullOrWhiteSpace(redisConnectionString))
    {
      throw new InvalidOperationException("ConnectionStrings:Redis is required.");
    }

    services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnectionString));
    services.AddSingleton<ICacheService, RedisCacheService>();
    return services;
  }
}
