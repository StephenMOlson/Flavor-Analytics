using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Application.Interfaces;

public interface IRecipeRepository
{
    Task<Recipe?> GetByIdAsync(int id);
    Task<IEnumerable<Recipe>> GetAllAsync();
    Task<int> AddAsync(Recipe recipe);
    Task UpdateAsync(Recipe recipe);
    Task DeleteAsync(int id);
    Task UpdateImageUrlAsync(int recipeId, string? imageUrl);

}
