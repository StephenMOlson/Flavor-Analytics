using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using FlavorAnalytics.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace FlavorAnalytics.Infrastructure.Services;

public class ImageService(IConfiguration configuration) : IImageService
{
    private readonly string _connectionString =
        configuration["AzureStorage:ConnectionString"]
        ?? throw new InvalidOperationException("AzureStorage:ConnectionString is not configured.");

    private readonly string _containerName =
        configuration["AzureStorage:ContainerName"]
        ?? throw new InvalidOperationException("AzureStorage:ContainerName is not configured.");

    public async Task<string> UploadRecipeImageAsync(
        int recipeId, Stream imageStream, string contentType)
    {
        var container = new BlobContainerClient(_connectionString, _containerName);

        // Use a consistent blob name per recipe so re-uploading replaces the old image
        var extension = contentType switch
        {
            "image/jpeg" => "jpg",
            "image/png" => "png",
            "image/webp" => "webp",
            _ => "jpg"
        };

        var blobName = $"recipe-{recipeId}.{extension}";
        var blobClient = container.GetBlobClient(blobName);

        await blobClient.UploadAsync(imageStream, overwrite: true);
        await blobClient.SetHttpHeadersAsync(new BlobHttpHeaders
        {
            ContentType = contentType
        });

        return blobClient.Uri.ToString();
    }

    public async Task DeleteRecipeImageAsync(string imageUrl)
    {
        var uri = new Uri(imageUrl);
        var blobName = Path.GetFileName(uri.LocalPath);
        var container = new BlobContainerClient(_connectionString, _containerName);
        var blobClient = container.GetBlobClient(blobName);
        await blobClient.DeleteIfExistsAsync();
    }
}