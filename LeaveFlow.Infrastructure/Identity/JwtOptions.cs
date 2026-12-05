namespace LeaveFlow.Infrastructure.Identity;

// Read from the "Jwt" section of appsettings or environment variables.
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "leaveflow-api";

    public string Audience { get; init; } = "leaveflow-web";

    // Must be at least 32 characters. Keep it secret and set it through environment variables.
    public string SigningKey { get; init; } = string.Empty;

    public int ExpiryMinutes { get; init; } = 60;
}
