using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Application.DTOs;
using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Application.Services;

public class RecipeService(IRecipeRepository recipeRepository, IUnitRepository unitRepository, IImageService imageService) : IRecipeService
{
    public async Task<IEnumerable<RecipeSummaryDto>> GetRecipeSummariesAsync()
    {
        var recipes = await recipeRepository.GetAllAsync();

        return recipes.Select(r => new RecipeSummaryDto(
            r.Id,
            r.Name,
            r.Description,
            r.PrepTimeMinutes + r.CookTimeMinutes,
            r.Servings,
            r.ImageUrl,
            r.Categories.Select(c => c.Name).ToList(),
            r.DateCreated
        ));
    }

    public async Task<Recipe?> GetByIdAsync(int id)
    {
        var recipe = await recipeRepository.GetByIdAsync(id);
        return recipe;
    }

    public async Task<Recipe?> GetScaledRecipeAsync(int id, decimal factor)
    {
        var recipe = await recipeRepository.GetByIdAsync(id);

        if (recipe is null || factor <= 0) return recipe;

        // Fetch all units so we can find the best fit after scaling
        var allUnits = (await unitRepository.GetAllAsync()).OrderByDescending(u => u.ConversionFactorToBase).ToList();

        // The Application Layer performs the "Business Logic" of scaling
        foreach (var ingredient in recipe.Ingredients)
        {
            if (ingredient.Unit is null) continue;

            // Convert current quantity to the "Base Value"
            decimal totalBaseValue = (ingredient.Quantity * ingredient.Unit.ConversionFactorToBase) * factor;

            var compatibleUnits = allUnits
                .Where(u => u.UnitTypeId == ingredient.Unit.UnitTypeId)
                .ToList();

            // Find the "Best Fit" unit. 
            // We look for the largest unit where the base value divided by the factor is >= 1.
            var bestUnit = compatibleUnits.
                FirstOrDefault(u => totalBaseValue / u.ConversionFactorToBase >= 1)
                ?? ingredient.Unit;

            // Update the ingredient with the new quantity and unit
            ingredient.Quantity = totalBaseValue / bestUnit.ConversionFactorToBase;
            ingredient.Unit = bestUnit;
            ingredient.UnitId = bestUnit.Id;
        }

        recipe.Servings = (int)Math.Round(recipe.Servings * factor);
        return recipe;
    }

    public async Task<int> CreateRecipeAsync(Recipe recipe)
    {
        // We could add validation here: "Does a recipe with this name already exist?"
        return await recipeRepository.AddAsync(recipe);
    }

    public async Task UpdateRecipeAsync(Recipe recipe)
    {
        await recipeRepository.UpdateAsync(recipe);
    }

    public async Task<string> UploadImageAsync(int recipeId, Stream imageStream, string contentType)
    {
        var imageUrl = await imageService.UploadRecipeImageAsync(recipeId, imageStream, contentType);
        await recipeRepository.UpdateImageUrlAsync(recipeId, imageUrl);
        return imageUrl;
    }

    public async Task DeleteImageAsync(int recipeId)
    {
        var recipe = await recipeRepository.GetByIdAsync(recipeId);
        if (recipe?.ImageUrl is not null)
            await imageService.DeleteRecipeImageAsync(recipe.ImageUrl);
        await recipeRepository.UpdateImageUrlAsync(recipeId, null);
    }
}