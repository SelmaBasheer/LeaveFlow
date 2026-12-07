using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace LeaveFlow.Infrastructure.Email;

public sealed class FrontendLinkBuilder : IFrontendLinkBuilder
{
    private readonly FrontendOptions _options;

    public FrontendLinkBuilder(IOptions<FrontendOptions> options)
    {
        _options = options.Value;
    }

    public string SetPasswordLink(string email, string token)
    {
        var baseUrl = _options.BaseUrl.TrimEnd('/');

        return $"{baseUrl}/set-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
    }
}
