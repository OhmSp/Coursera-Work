using Microsoft.OpenApi.Models;
using MiddlewareApiDemo.Middleware;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog for structured logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger/OpenAPI
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Middleware API Demo",
        Version = "v1",
        Description = "A comprehensive API demonstrating middleware concepts in ASP.NET Core",
        Contact = new OpenApiContact
        {
            Name = "API Support",
            Email = "support@example.com"
        }
    });
    
    // Add API key security definition
    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "API Key needed to access the endpoints. X-API-Key: demo-api-key-2024",
        In = ParameterLocation.Header,
        Name = "X-API-Key",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                },
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
    
    // Include XML comments for better documentation
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Configure the middleware pipeline
// Order matters - this is a critical concept!

// 1. Error handling middleware (should be first to catch all exceptions)
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Request logging middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// 3. HTTPS redirection (if in production)
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// 4. Authentication middleware
app.UseMiddleware<AuthenticationMiddleware>();

// 5. Swagger middleware (development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Middleware API Demo v1");
        c.RoutePrefix = "swagger";
    });
}

// 6. Authorization (built-in middleware)
app.UseAuthorization();

// 7. Map controllers
app.MapControllers();

// 8. Fallback for undefined routes
app.MapFallback(context =>
{
    context.Response.StatusCode = 404;
    return context.Response.WriteAsync("Endpoint not found");
});

// Log application startup
app.Lifetime.ApplicationStarted.Register(() =>
{
    Log.Information("Application started successfully");
});

app.Run();
