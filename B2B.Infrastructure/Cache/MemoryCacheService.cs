using B2B.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace B2B.Infrastructure.Cache;

public sealed class MemoryCacheService(
    IMemoryCache cache,
    ILogger<MemoryCacheService> logger
    ) : ICacheService
{
    private static readonly TimeSpan DefaultExpiry = TimeSpan.FromMinutes(5);
    private readonly HashSet<string> _keys = new();
    private readonly Lock _lock = new();

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
    {
        var value = cache.TryGetValue(key, out T? result) ? result : null;
        if (value is not null)
            logger.LogDebug("Cache hit: {Key}", key);
        else
            logger.LogDebug("Cache miss: {Key}", key);
        return Task.FromResult(value);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default)
        where T : class
    {
        var options = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(expiry ?? DefaultExpiry);

        cache.Set(key, value, options);

        lock (_lock)
            _keys.Add(key);

        logger.LogDebug("Cache set: {Key}", key);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken ct = default)
    {
        cache.Remove(key);
        lock (_lock)
            _keys.Remove(key);
        logger.LogDebug("Cache removed: {Key}", key);
        return Task.CompletedTask;
    }

    public Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        List<string> toRemove;
        lock (_lock)
            toRemove = _keys.Where(k => k.StartsWith(prefix, StringComparison.Ordinal)).ToList();

        foreach (var key in toRemove)
        {
            cache.Remove(key);
            lock (_lock)
                _keys.Remove(key);
        }

        logger.LogDebug("Cache cleared prefix: {Prefix} ({Count} keys)", prefix, toRemove.Count);
        return Task.CompletedTask;
    }
}
