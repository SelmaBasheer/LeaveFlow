using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface IPasswordSetLinkService
{
    Task<Result> SendAsync(
        string identityUserId,
        string email,
        string firstName,
        CancellationToken cancellationToken = default
    );
}
