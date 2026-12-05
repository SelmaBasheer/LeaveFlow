namespace LeaveFlow.Application.Interfaces.Services;

public interface ICurrentUserService
{
    // The login ID from the token's sub claim.
    string? UserId { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string role);
}
