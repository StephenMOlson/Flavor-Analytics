namespace FlavorAnalytics.Application.Interfaces;

public interface IImageService
{
    Task<string> UploadRecipeImageAsync(int recipeId, Stream imageStream, string contentType);
    Task DeleteRecipeImageAsync(string imageUrl);
}