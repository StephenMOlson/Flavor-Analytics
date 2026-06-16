using System.Net.Http.Json;
using FlavorAnalytics.Application.DTOs;
using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Web.Client.Services;

public class RecipeService(HttpClient http, ICacheService cache) : IRecipeService
{
    private const string SummariesKey = "recipe:summaries";
    private const string DetailKeyPrefix = "recipe:detail:";

    public async Task<List<RecipeSummaryDto>> GetSummariesAsync()
    {
        var cached = cache.Get<List<RecipeSummaryDto>>(SummariesKey);
        if (cached is not null)
            return cached;

        var result = await http.GetFromJsonAsync<List<RecipeSummaryDto>>("api/recipes")
            ?? [];

        cache.Set(SummariesKey, result, TimeSpan.FromMinutes(10));
        return result;
    }

    public async Task<Recipe?> GetByIdAsync(int id)
    {
        var key = $"{DetailKeyPrefix}{id}";
        var cached = cache.Get<Recipe>(key);
        if (cached is not null)
            return cached;

        var result = await http.GetFromJsonAsync<Recipe>($"api/recipes/{id}");

        if (result is not null)
            cache.Set(key, result, TimeSpan.FromMinutes(10));

        return result;
    }

    public async Task<Recipe?> GetScaledAsync(int id, decimal factor)
    {
        // Scaled recipes are not cached — they are derived views,
        // not source-of-truth data. Always fetch fresh.
        return await http.GetFromJsonAsync<Recipe>($"api/recipes/{id}/scale/{factor}");
    }

    public async Task<int> CreateAsync(Recipe recipe)
    {
        var response = await http.PostAsJsonAsync("api/recipes", recipe);
        response.EnsureSuccessStatusCode();

        // Invalidate the summary list so the new recipe appears
        cache.Invalidate(SummariesKey);

        // The API returns 201 with the new ID in the Location header
        var created = await response.Content.ReadFromJsonAsync<Recipe>();
        return created?.Id ?? 0;
    }

    public async Task UpdateAsync(Recipe recipe)
    {
        var response = await http.PutAsJsonAsync($"api/recipes/", recipe);
        response.EnsureSuccessStatusCode();

        cache.Invalidate(SummariesKey);
        cache.Invalidate($"{DetailKeyPrefix}{recipe.Id}");
    }

    public async Task<string?> UploadImageAsync(
    int recipeId, Stream imageStream, string fileName, string contentType)
    {
        using var content = new MultipartFormDataContent();
        using var streamContent = new StreamContent(imageStream);
        streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
        content.Add(streamContent, "file", fileName);

        var response = await http.PostAsync($"api/recipes/{recipeId}/image", content);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ImageUploadResult>();

        // Invalidate cache so updated ImageUrl is reflected
        cache.Invalidate($"{DetailKeyPrefix}{recipeId}");
        cache.Invalidate(SummariesKey);

        return result?.ImageUrl;
    }

    public async Task DeleteImageAsync(int recipeId)
    {
        await http.DeleteAsync($"api/recipes/{recipeId}/image");
        cache.Invalidate($"{DetailKeyPrefix}{recipeId}");
        cache.Invalidate(SummariesKey);
    }

    private record ImageUploadResult(string ImageUrl);
}