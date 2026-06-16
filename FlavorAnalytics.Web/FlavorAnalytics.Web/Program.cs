using FlavorAnalytics.Web.Client.Services;
using FlavorAnalytics.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Razor components with WASM interactivity
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

// API base URL — read from config so dev vs prod is handled cleanly
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl is not configured.");

// HttpClient for server-side pre-rendering
builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
});

// Same services as the client — needed for SSR pre-rendering pass
builder.Services.AddSingleton<ICacheService, CacheService>();
builder.Services.AddScoped<IRecipeService, RecipeService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUnitService, UnitService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(FlavorAnalytics.Web.Client._Imports).Assembly);

// Expose configuration to WASM client
app.MapGet("/api/config", (IConfiguration config) => new
{
    ApiBaseUrl = config["ApiBaseUrl"]
});

app.Run();