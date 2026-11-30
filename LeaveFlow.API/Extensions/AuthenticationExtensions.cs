using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace LeaveFlow.API.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddKeycloakAuthentication(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = configuration["Keycloak:Authority"];

                options.Audience = configuration["Keycloak:Audience"];

                options.RequireHttpsMetadata = configuration.GetValue<bool>(
                    "Keycloak:RequireHttpsMetadata",
                    true
                );

                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    NameClaimType = "preferred_username",
                    RoleClaimType = "role",

                    ClockSkew = TimeSpan.FromSeconds(30),
                };

                options.Events = new JwtBearerEvents { OnTokenValidated = MapRealmRoles };
            });

        services.AddAuthorization();

        return services;
    }

    private static Task MapRealmRoles(TokenValidatedContext context)
    {
        if (context.Principal?.Identity is not ClaimsIdentity identity)
        {
            return Task.CompletedTask;
        }

        var realmAccess = identity.FindFirst("realm_access");

        if (realmAccess is null)
        {
            return Task.CompletedTask;
        }

        using var document = JsonDocument.Parse(realmAccess.Value);

        if (
            document.RootElement.TryGetProperty("roles", out var roles)
            && roles.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var role in roles.EnumerateArray())
            {
                if (role.ValueKind != JsonValueKind.String)
                {
                    continue;
                }

                var roleName = role.GetString();

                if (
                    !string.IsNullOrWhiteSpace(roleName)
                    && !identity.HasClaim(identity.RoleClaimType, roleName)
                )
                {
                    identity.AddClaim(new Claim(identity.RoleClaimType, roleName));
                }
            }
        }

        return Task.CompletedTask;
    }
}
