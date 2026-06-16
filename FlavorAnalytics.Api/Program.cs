using FlavorAnalytics.Application;
using FlavorAnalytics.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// DATABASE CONNECTION
// Pulls from appsettings.json or User Secrets.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// LAYER REGISTRATION
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddApplication();

// Add services to the container.
builder.Services.AddControllers();

// SWAGGER / OPENAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS - Allows Blazor app to talk to the  API
builder.Services.AddCors(options =>
{
    options.AddPolicy("WebClient", policy =>
    {
        policy.WithOrigins(
            "https://flavoranalytics-web-ckbzarh7avg2gtch.centralus-01.azurewebsites.net",
            "https://localhost:7031") // keep local dev working
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("WebClient");

app.UseAuthorization();

app.MapControllers();

app.Run();
