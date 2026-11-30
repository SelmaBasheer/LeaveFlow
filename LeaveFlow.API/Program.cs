using LeaveFlow.API.Services;
using LeaveFlow.Application;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Database connection string is missing.");

// Application services
builder.Services.AddApplication();

// Infrastructure services
builder.Services.AddInfrastructure(connectionString);

// Current user services
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// API services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
