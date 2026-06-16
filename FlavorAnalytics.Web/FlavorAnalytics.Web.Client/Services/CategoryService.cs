using System.Net.Http.Json;
using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Web.Client.Services;

public class CategoryService(HttpClient http, ICacheService cache) : ICategoryService
{
    private const string CacheKey = "categories:all";

    public async Task<List<Category>> GetAllAsync()
    {
        var cached = cache.Get<List<Category>>(CacheKey);
        if (cached is not null)
            return cached;

        var result = await http.GetFromJsonAsync<List<Category>>("api/categories")
            ?? [];

        // Categories are reference data — cache for the entire session
        cache.Set(CacheKey, result);
        return result;
    }

    public async Task<Category> CreateAsync(string name)
    {
        var response = await http.PostAsJsonAsync("api/categories", new { Name = name });
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<Category>()
            ?? throw new InvalidOperationException("Failed to create category.");

        // Invalidate the cache so the new category appears in future loads
        cache.Invalidate(CacheKey);

        return created;
    }
}