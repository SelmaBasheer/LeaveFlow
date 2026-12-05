using LeaveFlow.Application.DTOs.Auth;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

// Sign-in and password operations. Controllers call this, and nothing else.
public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default
    );

    // identityUserId comes from the signed-in token, never from the request body,
    // so a person can only change their own password.
    Task<Result> ChangePasswordAsync(
        string identityUserId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default
    );
}
