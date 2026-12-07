using System.Text.Json.Serialization;
using LeaveFlow.API.Constants;
using LeaveFlow.API.ExceptionHandlers;
using LeaveFlow.API.Extensions;
using LeaveFlow.API.Services;
using LeaveFlow.Application;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Infrastructure;
using LeaveFlow.Infrastructure.Configuration;
using LeaveFlow.Infrastructure.Identity;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Database connection string is missing.");

// Services
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<EmailOptions>(
    builder.Configuration.GetSection(EmailOptions.SectionName)
);
builder.Services.Configure<FrontendOptions>(
    builder.Configuration.GetSection(FrontendOptions.SectionName)
);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddPasswordSetLinks();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddCorsConfiguration(builder.Configuration);
builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddOpenApi();

var app = builder.Build();

// Startup: migrations first, then the bootstrap admin, which needs the database.
await app.ApplyMigrationsIfEnabledAsync();
await app.EnsureBootstrapAdminAsync();

// Request pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Behind a TLS-terminating proxy (nginx in Docker), set Hosting:UseHttpsRedirection=false.
if (app.Configuration.GetValue("Hosting:UseHttpsRedirection", true))
{
    app.UseHttpsRedirection();
}

app.UseRouting();
app.UseCors(ApiConstants.CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
