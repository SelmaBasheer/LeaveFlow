using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Services;

// Creates the one-time token, builds the link, and emails it.
public sealed class PasswordSetLinkService : IPasswordSetLinkService
{
    private readonly IEmailSender _emailSender;
    private readonly IFrontendLinkBuilder _linkBuilder;
    private readonly IIdentityAccountService _identityAccountService;

    public PasswordSetLinkService(
        IEmailSender emailSender,
        IFrontendLinkBuilder linkBuilder,
        IIdentityAccountService identityAccountService
    )
    {
        _emailSender = emailSender;
        _linkBuilder = linkBuilder;
        _identityAccountService = identityAccountService;
    }

    public async Task<Result> SendAsync(
        string identityUserId,
        string email,
        string firstName,
        CancellationToken cancellationToken = default
    )
    {
        var tokenResult = await _identityAccountService.GeneratePasswordSetTokenAsync(
            identityUserId,
            cancellationToken
        );

        if (tokenResult.IsFailure)
        {
            return Result.Failure(tokenResult.Error);
        }

        var link = _linkBuilder.SetPasswordLink(email, tokenResult.Value);

        var message = new EmailMessage(
            email,
            "Set your LeaveFlow password",
            $"Hello {firstName},\n\nSet your LeaveFlow password using this link. It is valid for 24 hours and can be used once:\n{link}",
            $"<p>Hello {firstName},</p>"
                + "<p>Set your LeaveFlow password using the link below. It is valid for 24 hours and can be used once.</p>"
                + $"<p><a href=\"{link}\">Set my password</a></p>"
        );

        return await _emailSender.SendAsync(message, cancellationToken);
    }
}
