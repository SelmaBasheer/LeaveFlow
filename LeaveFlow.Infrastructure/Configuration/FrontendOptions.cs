namespace LeaveFlow.Infrastructure.Configuration;

public sealed class FrontendOptions
{
    public const string SectionName = "Frontend";

    // Where the web app runs. The set-password link is built on this address.
    public string BaseUrl { get; init; } = string.Empty;
}
