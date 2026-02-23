using System.Text.Json;

namespace SharedKernel.Caching;

public interface ICacheService
{
  Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
  Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default);
  Task RemoveAsync(string key, CancellationToken cancellationToken = default);
}

internal static class CacheJson
{
  public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}
