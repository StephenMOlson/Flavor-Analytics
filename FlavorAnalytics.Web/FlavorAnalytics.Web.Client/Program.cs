using FlavorAnalytics.Web.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Net.Http.Json;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// First, create a temporary HttpClient to fetch config from the Blazor server
var tempHttp = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
var config = await tempHttp.GetFromJsonAsync<ClientConfig>("/api/config");
var apiBaseUrl = config?.ApiBaseUrl ?? builder.HostEnvironment.BaseAddress;

// Register the real HttpClient pointing at the API
builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
});

// Cache — singleton so it persists across page navigations
builder.Services.AddSingleton<ICacheService, CacheService>();

// Domain services
builder.Services.AddScoped<IRecipeService, RecipeService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUnitService, UnitService>();

await builder.Build().RunAsync();

// Local record for deserialization
record ClientConfig(string ApiBaseUrl);