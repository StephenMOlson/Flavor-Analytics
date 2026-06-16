using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Infrastructure.Repositories;
using FlavorAnalytics.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FlavorAnalytics.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // Registering Repositories
        // Using AddScoped because we want a new instance for every HTTP request.
        services.AddScoped<IRecipeRepository>(sp => new RecipeRepository(connectionString));
        services.AddScoped<ICategoryRepository>(sp => new CategoryRepository(connectionString));
        services.AddScoped<IUnitRepository>(sp => new UnitRepository(connectionString));

        services.AddScoped<IImageService, ImageService>();

        return services;
    }
}