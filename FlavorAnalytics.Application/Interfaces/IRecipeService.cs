using FlavorAnalytics.Application.DTOs;
using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Application.Interfaces;

public interface IRecipeService
{
    Task<IEnumerable<RecipeSummaryDto>> GetRecipeSummariesAsync();
    Task<Recipe?> GetByIdAsync(int id);
    Task<Recipe?> GetScaledRecipeAsync(int id, decimal factor); 
    Task<int> CreateRecipeAsync(Recipe recipe);
    Task UpdateRecipeAsync(Recipe recipe);
    Task<string> UploadImageAsync(int recipeId, Stream imageStream, string contentType);
    Task DeleteImageAsync(int recipeId);
}