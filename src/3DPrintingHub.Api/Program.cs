using Microsoft.EntityFrameworkCore;
using _3DPrintingHub.Application;
using _3DPrintingHub.Api.Data;
using _3DPrintingHub.Api.HealthChecks;
using _3DPrintingHub.Api.Middleware;
using _3DPrintingHub.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// ====================================================
// 1. CONFIGURACIÓN DE SERVICIOS (Dependency Injection)
// ====================================================

// Base de Datos
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database");

// Servicios de Aplicación (Application Layer)
builder.Services.AddApplicationServices();

// Controladores y Configuración JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// CORS (Para tu frontend en Angular)
var allowedOrigins = builder.Configuration["AllowedOrigin"] ?? "http://localhost:4200";
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy => 
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


// ====================================================
// 2. PIPELINE DE MIDDLEWARES (HTTP Request Pipeline)
// ====================================================

var app = builder.Build();

app.UseGlobalExceptionHandler();

// Migraciones automáticas y Seeding
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    var dataSource = dbContext.Database.GetDbConnection().DataSource;
    if (string.IsNullOrWhiteSpace(dataSource))
    {
        app.Logger.LogWarning("SQLite connection has no database file path configured.");
    }
    else if (dataSource == ":memory:")
    {
        app.Logger.LogInformation("Using an in-memory SQLite database.");
    }
    else
    {
        var databasePath = Path.GetFullPath(dataSource);
        if (File.Exists(databasePath))
        {
            app.Logger.LogInformation("Using existing SQLite database at {DatabasePath}", databasePath);
        }
        else
        {
            app.Logger.LogWarning(
                "SQLite database file {DatabasePath} does not exist; startup will attempt to initialize a new database. Verify this is the intended data location.",
                databasePath);
        }
    }

    dbContext.Database.Migrate();
    
    await SettingsSeeder.SeedAsync(dbContext);
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("AllowFrontend");

// Mapeo de Endpoints
app.MapControllers();
// Liveness probe consumed by docker-compose.yml.
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }