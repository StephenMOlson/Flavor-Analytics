using Microsoft.Extensions.DependencyInjection;
using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Application.Services;

namespace FlavorAnalytics.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register our Application Services
        services.AddScoped<IRecipeService, RecipeService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IUnitService, UnitService>();

        return services;
    }
}