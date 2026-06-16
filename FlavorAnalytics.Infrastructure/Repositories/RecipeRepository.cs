using Dapper;
using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Domain.Entities;
using FlavorAnalytics.Infrastructure.Helpers;
using FlavorAnalytics.Infrastructure.Services;
using Microsoft.Data.SqlClient;

namespace FlavorAnalytics.Infrastructure.Repositories;

public class RecipeRepository(string connectionString) : IRecipeRepository
{
    public async Task<int> AddAsync(Recipe recipe)
    {

        return await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Insert the Recipe and get the identity Id.
                const string recipeSql = """
                INSERT INTO FA.Recipes (Name, Description, Servings, ServingSize, PrepTimeMinutes, CookTimeMinutes, Notes, DateCreated)
                VALUES (@Name, @Description, @Servings, @ServingSize, @PrepTimeMinutes, @CookTimeMinutes, @Notes, @DateCreated);

                SELECT CAST(SCOPE_IDENTITY() as int);
                """;

                var recipeId = await connection.ExecuteScalarAsync<int>(recipeSql, recipe, transaction);
                recipe.Id = recipeId;

                // Insert Ingredients.
                if (recipe.Ingredients.Count > 0)
                {
                    const string ingredientsSql = """
                    INSERT INTO FA.Ingredients (RecipeId, UnitId, Name, Quantity, Notes)
                    VALUES (@RecipeId, @UnitId, @Name, @Quantity, @Notes);
                    """;

                    // Set the Foreign Key for each Ingredient.
                    foreach (var ingredient in recipe.Ingredients)
                    {
                        ingredient.RecipeId = recipeId;
                    }

                    await connection.ExecuteAsync(ingredientsSql, recipe.Ingredients, transaction);
                }

                // Insert Instructions.
                if (recipe.Instructions.Count > 0)
                {
                    const string instructionsSql = """
                    INSERT INTO FA.Instructions (RecipeId, StepNumber, Description)
                    VALUES (@RecipeId, @StepNumber, @Description);
                    """;

                    // Set the Foreign Key for each Instruction.
                    foreach (var instruction in recipe.Instructions)
                    {
                        instruction.RecipeId = recipeId;
                    }

                    await connection.ExecuteAsync(instructionsSql, recipe.Instructions, transaction);
                }

                // Insert Categories
                if (recipe.Categories.Count > 0)
                {
                    var categorySql = """
                        INSERT INTO FA.RecipeCategories (RecipeId, CategoryId)
                    VALUES (@RecipeId, @CategoryId);
                    """;

                    // Create anonymous object that matches the @RecipeId and @CategoryId in the SQL.
                    var categoryLinks = recipe.Categories.Select(c => new
                    {
                        RecipeId = recipeId,
                        CategoryId = c.Id
                    });

                    await connection.ExecuteAsync(categorySql, categoryLinks, transaction);
                }

                // Commit everything.
                await transaction.CommitAsync();
                return recipeId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });
    }

    public async Task<IEnumerable<Recipe>> GetAllAsync()
    {
        return await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);

            var sql = """
            SELECT r.*, c.*
            FROM FA.Recipes r
            LEFT JOIN FA.RecipeCategories rc ON r.Id = rc.RecipeId
            LEFT JOIN FA.Categories c ON rc.CategoryId = c.Id
            ORDER BY r.DateCreated DESC
            """;

            // Using a dictionary to ensure we only create a single Recipe object
            var recipeDictionary = new Dictionary<int, Recipe>();

            var result = await connection.QueryAsync<Recipe, Category, Recipe>(
                sql,
                (recipe, category) =>
                {
                    if (!recipeDictionary.TryGetValue(recipe.Id, out var currentRecipe))
                    {
                        currentRecipe = recipe;
                        recipeDictionary.Add(currentRecipe.Id, currentRecipe);
                    }

                    if (category is not null && !currentRecipe.Categories.Any(cat => cat.Id == category.Id))
                    {
                        currentRecipe.Categories.Add(category);
                    }

                    return currentRecipe;
                },
                splitOn: "Id"
            );

            return recipeDictionary.Values;
        });
    }

    public async Task<Recipe?> GetByIdAsync(int id)
    {
        return await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);

            var sql = """
            SELECT 
                
                r.*, 
                i.*, 
                u.*, 
                ins.*, 
                c.*
            FROM FA.Recipes r
            LEFT JOIN FA.Ingredients i ON r.Id = i.RecipeId
            LEFT JOIN FA.Units u ON i.UnitId = u.Id
            LEFT JOIN FA.Instructions ins ON r.Id = ins.RecipeId
            LEFT JOIN FA.RecipeCategories rc ON r.Id = rc.RecipeId
            LEFT JOIN FA.Categories c ON rc.CategoryId = c.Id
            WHERE r.Id = @Id
            """;

            // Using a dictionary to ensure we only create a single Recipe object
            // even though the SQL will probably return multiple rows (one for each ingredient/instruction)
            var recipeDictionary = new Dictionary<int, Recipe>();

            var result = await connection.QueryAsync<Recipe, Ingredient, Unit, Instruction, Category, Recipe>(
                sql,
                (recipe, ingredient, unit, instruction, category) =>
                {
                    if (!recipeDictionary.TryGetValue(recipe.Id, out var currentRecipe))
                    {
                        currentRecipe = recipe;
                        recipeDictionary.Add(currentRecipe.Id, currentRecipe);
                    }

                    // Map the Unit to the Ingredient
                    if (ingredient is not null)
                    {
                        ingredient.Unit = unit;
                        if (!currentRecipe.Ingredients.Any(i => i.Id == ingredient.Id))
                            currentRecipe.Ingredients.Add(ingredient);
                    }

                    // Add the Instruction
                    if (instruction is not null && !currentRecipe.Instructions.Any(ins => ins.Id == instruction.Id))
                    {
                        currentRecipe.Instructions.Add(instruction);
                    }

                    // Add the Category
                    if (category is not null && !currentRecipe.Categories.Any(cat => cat.Id == category.Id))
                    {
                        currentRecipe.Categories.Add(category);
                    }

                    return currentRecipe;
                },
                new { Id = id },
                splitOn: "Id, Id, Id, Id"
            );

            return recipeDictionary.Values.FirstOrDefault();
        });
    }

    public async Task UpdateAsync(Recipe recipe)
    {
        await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Update the main recpie
                var recipeSql = """
                UPDATE FA.Recipes 
                SET Name = @Name, 
                    Description = @Description, 
                    Servings = @Servings, 
                    ServingSize = @ServingSize, 
                    PrepTimeMinutes = @PrepTimeMinutes, 
                    CookTimeMinutes = @CookTimeMinutes, 
                    Notes = @Notes
                WHERE Id = @Id
                """;

                await connection.ExecuteAsync(recipeSql, recipe, transaction);

                // Clear the existing child data.
                var clearSql = """
                DELETE FROM FA.Ingredients WHERE RecipeId = @Id;
                DELETE FROM FA.Instructions WHERE RecipeId = @Id;
                DELETE FROM FA.RecipeCategories WHERE RecipeId = @Id;
                """;

                await connection.ExecuteAsync(clearSql, new { Id = recipe.Id }, transaction);

                // Re-Insert the Ingredients
                if (recipe.Ingredients.Count > 0)
                {
                    var ingredientSql = """
                    INSERT INTO FA.Ingredients (RecipeId, UnitId, Name, Quantity, Notes)
                    VALUES (@RecipeId, @UnitId, @Name, @Quantity, @Notes);
                    """;

                    // Ensure every Ingredient has the correct RecipeId assigned
                    foreach (var i in recipe.Ingredients)
                    {
                        i.RecipeId = recipe.Id;
                    }
                    await connection.ExecuteAsync(ingredientSql, recipe.Ingredients, transaction);
                }

                // Re-Insert the Instructions
                if (recipe.Instructions.Count > 0)
                {
                    var instructionSql = """
                    INSERT INTO FA.Instructions (RecipeId, StepNumber, Description)
                    VALUES (@RecipeId, @StepNumber, @Description);
                    """;


                    // Ensure every Instruction has the correct RecipeId assigned
                    foreach (var ins in recipe.Instructions)
                    {
                        ins.RecipeId = recipe.Id;
                    }
                    await connection.ExecuteAsync(instructionSql, recipe.Instructions, transaction);
                }

                // Re-Insert the Categories
                if (recipe.Categories.Count > 0)
                {
                    var categorySql = """
                    INSERT INTO FA.RecipeCategories (RecipeId, CategoryId)
                    VALUES (@RecipeId, @CategoryId);
                    """;

                    // Create anonymous object that matches the @RecipeId and @CategoryId in the SQL.
                    var categoryLinks = recipe.Categories.Select(c => new
                    {
                        RecipeId = recipe.Id,
                        CategoryId = c.Id
                    });

                    await connection.ExecuteAsync(categorySql, categoryLinks, transaction);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = new SqlConnection(connectionString);

        // ON DELETE CASCADE handles the child tables, so only need to delete the recipe. 
        var sql = """
            DELETE FROM FA.Recipes 
            WHERE Id = @Id
            """;

        await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task UpdateImageUrlAsync(int recipeId, string? imageUrl)
    {
        using var connection = new SqlConnection(connectionString);
        var sql = """
            UPDATE FA.Recipes SET ImageUrl = @ImageUrl WHERE Id = @Id
            """;

        await connection.ExecuteAsync(sql, new { ImageUrl = imageUrl, Id = recipeId });
    }
}
