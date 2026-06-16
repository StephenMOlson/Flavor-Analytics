namespace FlavorAnalytics.Web.Client.Services;

public interface ICacheService
{
    T? Get<T>(string key);
    void Set<T>(string key, T value, TimeSpan? expiry = null);
    void Invalidate(string key);
    void InvalidatePrefix(string prefix);
}