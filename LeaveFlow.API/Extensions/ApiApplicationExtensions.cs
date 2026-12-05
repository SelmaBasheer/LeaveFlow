using LeaveFlow.Application.DTOs.Bootstrap;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.API.Extensions;

public static class ApiApplicationExtensions
{
    // Applies pending migrations when Database:ApplyMigrationsOnStartup is true (Docker turns it on).
    public static async Task ApplyMigrationsIfEnabledAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        {
            return;
        }

        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<LeaveFlowDbContext>();

        await dbContext.Database.MigrateAsync();
    }

    // Creates the first administrator when none exists. Does nothing once an admin exists.
    public static async Task EnsureBootstrapAdminAsync(this WebApplication app)
    {
        var email = app.Configuration["Bootstrap:AdminEmail"];

        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        var settings = new BootstrapAdminSettings(
            Email: email,
            FirstName: NonEmptyOr(app.Configuration["Bootstrap:AdminFirstName"], "System"),
            LastName: NonEmptyOr(app.Configuration["Bootstrap:AdminLastName"], "Administrator"),
            Password: app.Configuration["Bootstrap:AdminPassword"] ?? string.Empty
        );

        using var scope = app.Services.CreateScope();

        var bootstrapService = scope.ServiceProvider.GetRequiredService<IAdminBootstrapService>();

        var result = await bootstrapService.EnsureBootstrapAdminAsync(settings);

        if (result.IsFailure)
        {
            throw new InvalidOperationException(
                $"The bootstrap administrator could not be created: {result.Error.Message}"
            );
        }
    }

    private static string NonEmptyOr(string? value, string fallback)
    {
        return string.IsNullOrWhiteSpace(value) ? fallback : value;
    }
}
