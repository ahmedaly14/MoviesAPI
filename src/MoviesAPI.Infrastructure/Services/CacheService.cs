using Microsoft.Extensions.Caching.Memory;
using MoviesAPI.Application.Interfaces.Services;

namespace MoviesAPI.Infrastructure.Services;

public class CacheService(IMemoryCache cache) : ICacheService
{
    private static readonly TimeSpan DefaultExpiry = TimeSpan.FromMinutes(10);
    public T? Get<T>(string key) => cache.TryGetValue(key, out T? value) ? value : default;
    public void Set<T>(string key, T value, TimeSpan? expiration = null) => cache.Set(key, value, expiration ?? DefaultExpiry);
    public void Remove(string key) => cache.Remove(key);
    public bool TryGet<T>(string key, out T? value) => cache.TryGetValue(key, out value);
}
