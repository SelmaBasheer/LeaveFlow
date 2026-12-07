namespace LeaveFlow.Infrastructure.Configuration;

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    // Brevo API key. Keep it in user secrets in development and in the host's environment in production.
    public string ApiKey { get; init; } = string.Empty;

    // Must be a sender address verified in Brevo.
    public string SenderEmail { get; init; } = string.Empty;

    public string SenderName { get; init; } = "LeaveFlow";

    // Development only: when no API key is set, log the email instead of failing.
    public bool UseConsoleFallback { get; init; }
}
