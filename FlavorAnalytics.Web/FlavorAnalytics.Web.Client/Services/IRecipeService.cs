using FlavorAnalytics.Application.DTOs;
using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Web.Client.Services;

public interface IRecipeService
{
    Task<List<RecipeSummaryDto>> GetSummariesAsync();
    Task<Recipe?> GetByIdAsync(int id);
    Task<Recipe?> GetScaledAsync(int id, decimal factor);
    Task<int> CreateAsync(Recipe recipe);
    Task UpdateAsync(Recipe recipe);
    Task<string?> UploadImageAsync(int recipeId, Stream imageStream, string fileName, string contentType);
    Task DeleteImageAsync(int recipeId);
}