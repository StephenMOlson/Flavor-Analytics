namespace FlavorAnalytics.Domain.Entities;

public class Ingredient
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }

    // Relationship
    public int UnitId { get; set; }
    public Unit? Unit { get; set; }
}