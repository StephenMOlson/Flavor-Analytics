using System.Net.Http.Json;
using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Web.Client.Services;

public class UnitService(HttpClient http, ICacheService cache) : IUnitService
{
    private const string CacheKey = "units:all";

    public async Task<List<Unit>> GetAllAsync()
    {
        var cached = cache.Get<List<Unit>>(CacheKey);
        if (cached is not null)
            return cached;

        var result = await http.GetFromJsonAsync<List<Unit>>("api/units")
            ?? [];

        // Units are reference data — cache for the entire session
        cache.Set(CacheKey, result);
        return result;
    }
}