namespace FlavorAnalytics.Domain.Entities;

public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Servings { get; set; }
    public string? ServingSize { get; set; }
    public int PrepTimeMinutes { get; set; }
    public int CookTimeMinutes { get; set; }
    public string? Notes { get; set; }
    public string? ImageUrl { get; set; }

    public DateTimeOffset DateCreated { get; set; } = DateTimeOffset.UtcNow;

    // Relationships
    public List<Ingredient> Ingredients { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public List<Instruction> Instructions { get; set; } = [];
}