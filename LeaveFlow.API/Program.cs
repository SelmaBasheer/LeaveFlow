using System.Text.Json.Serialization;
using LeaveFlow.API.Constants;
using LeaveFlow.API.ExceptionHandlers;
using LeaveFlow.API.Extensions;
using LeaveFlow.API.Services;
using LeaveFlow.Application;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Database connection string is missing.");

// Application and Infrastructure
builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);

// Current user
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Authentication and Authorization
builder.Services.AddKeycloakAuthentication(builder.Configuration);

// CORS
builder.Services.AddCorsConfiguration(builder.Configuration);

// Controllers and JSON serialization
builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Global exception handling
app.UseExceptionHandler();

// Development configuration
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors(ApiConstants.CorsPolicy);

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
