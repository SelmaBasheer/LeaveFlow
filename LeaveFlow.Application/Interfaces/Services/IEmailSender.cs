using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface IEmailSender
{
    Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}

public sealed record EmailMessage(string To, string Subject, string TextBody, string HtmlBody);
