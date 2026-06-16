namespace FlavorAnalytics.Web.Client.Services;

public class CacheService : ICacheService
{
    private record CacheEntry<T>(T Value, DateTimeOffset? ExpiresAt);

    private readonly Dictionary<string, object> _cache = [];

    public T? Get<T>(string key)
    {
        if (!_cache.TryGetValue(key, out var entry))
            return default;

        if (entry is not CacheEntry<T> typed)
            return default;

        if (typed.ExpiresAt.HasValue && typed.ExpiresAt.Value < DateTimeOffset.UtcNow)
        {
            _cache.Remove(key);
            return default;
        }

        return typed.Value;
    }

    public void Set<T>(string key, T value, TimeSpan? expiry = null)
    {
        DateTimeOffset? expiresAt = expiry.HasValue
            ? DateTimeOffset.UtcNow.Add(expiry.Value)
            : null;

        _cache[key] = new CacheEntry<T>(value, expiresAt);
    }

    public void Invalidate(string key) =>
        _cache.Remove(key);

    public void InvalidatePrefix(string prefix)
    {
        var keys = _cache.Keys
            .Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var key in keys)
            _cache.Remove(key);
    }
}