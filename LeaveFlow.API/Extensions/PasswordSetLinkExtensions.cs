using LeaveFlow.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveFlow.API.Extensions;

public static class PasswordSetLinkExtensions
{
    // Registers the token provider behind password-set links. It lives in the API project because
    // the Infrastructure class library cannot reference these ASP.NET Core Identity types.
    public static IServiceCollection AddPasswordSetLinks(this IServiceCollection services)
    {
        services.AddDataProtection();

        // Each link expires after 24 hours.
        services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromHours(24)
        );

        new IdentityBuilder(typeof(ApplicationUser), services).AddTokenProvider<
            DataProtectorTokenProvider<ApplicationUser>
        >(TokenOptions.DefaultProvider);

        return services;
    }
}
