using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Web.Client.Models;

public class RecipeEditModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PrepTimeMinutes { get; set; }
    public int CookTimeMinutes { get; set; }
    public int Servings { get; set; }
    public string? ServingSize { get; set; }
    public string? Notes { get; set; }
    public List<int> SelectedCategoryIds { get; set; } = [];
    public List<IngredientEditRow> Ingredients { get; set; } = [];
    public List<InstructionEditRow> Instructions { get; set; } = [];

    public Recipe ToRecipe(List<Category> allCategories) => new()
    {
        Id = Id,
        Name = Name.Trim(),
        Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
        PrepTimeMinutes = PrepTimeMinutes,
        CookTimeMinutes = CookTimeMinutes,
        Servings = Servings,
        ServingSize = string.IsNullOrWhiteSpace(ServingSize) ? null : ServingSize.Trim(),
        Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim(),
        Categories = allCategories
            .Where(c => SelectedCategoryIds.Contains(c.Id))
            .ToList(),
        Ingredients = Ingredients
            .Where(i => !string.IsNullOrWhiteSpace(i.Name))
            .Select(i => i.ToIngredient())
            .ToList(),
        Instructions = Instructions
            .Where(i => !string.IsNullOrWhiteSpace(i.Description))
            .Select((i, idx) => i.ToInstruction(idx + 1))
            .ToList()
    };

    public static RecipeEditModel FromRecipe(Recipe recipe) => new()
    {
        Id = recipe.Id,
        Name = recipe.Name,
        Description = recipe.Description,
        PrepTimeMinutes = recipe.PrepTimeMinutes,
        CookTimeMinutes = recipe.CookTimeMinutes,
        Servings = recipe.Servings,
        ServingSize = recipe.ServingSize,
        Notes = recipe.Notes,
        SelectedCategoryIds = recipe.Categories.Select(c => c.Id).ToList(),
        Ingredients = recipe.Ingredients
            .Select(IngredientEditRow.FromIngredient)
            .ToList(),
        Instructions = recipe.Instructions
            .OrderBy(i => i.StepNumber)
            .Select(InstructionEditRow.FromInstruction)
            .ToList()
    };
}

public class IngredientEditRow
{
    public Guid RowId { get; set; } = Guid.NewGuid();
    public decimal Quantity { get; set; }
    public int? UnitId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public Ingredient ToIngredient() => new()
    {
        Quantity = Quantity,
        UnitId = UnitId ?? 0,
        Name = Name.Trim(),
        Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim()
    };

    public static IngredientEditRow FromIngredient(Ingredient i) => new()
    {
        Quantity = i.Quantity,
        UnitId = i.UnitId,
        Name = i.Name,
        Notes = i.Notes
    };
}

public class InstructionEditRow
{
    public Guid RowId { get; set; } = Guid.NewGuid();
    public string Description { get; set; } = string.Empty;

    public Instruction ToInstruction(int stepNumber) => new()
    {
        StepNumber = stepNumber,
        Description = Description.Trim()
    };

    public static InstructionEditRow FromInstruction(Instruction i) => new()
    {
        Description = i.Description
    };
}