namespace FlavorAnalytics.Application.DTOs;

public record RecipeSummaryDto(
    int Id,
    string Name,
    string? Description,
    int TotalTime,
    int Servings,
    string? ImageUrl,
    List<string> CategoryNames,
    DateTimeOffset DateCreated
    );