using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

// The application's only view of sign-in accounts. The implementation uses ASP.NET Core Identity,
// so no service above this interface needs to know about Identity types.
public interface IIdentityAccountService
{
    // Creates a login for the email. With a password, the login can sign in at once (used for the
    // bootstrap admin). With null, the login has no password until the person sets one from the link.
    Task<Result<IssuedAccount>> CreateAccountAsync(
        string email,
        string? password = null,
        CancellationToken cancellationToken = default
    );

    // Creates the one-time token used in the set-password link. Its lifetime is set in the API.
    Task<Result<string>> GeneratePasswordSetTokenAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    );

    // Checks the token, saves the new password and clears the must-change flag.
    Task<Result> SetPasswordAsync(
        string identityUserId,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default
    );

    // Used on an admin reset: removes the current password, so only the new link can set one.
    Task<Result> ClearPasswordAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    );

    // Checks the email and password. Returns the login ID and whether the person must change the password.
    Task<Result<SignInCheck>> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default
    );

    Task<Result> ChangePasswordAsync(
        string identityUserId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default
    );

    // Keeps the login's email in step with the employee's email.
    Task<Result> UpdateEmailAsync(
        string identityUserId,
        string email,
        CancellationToken cancellationToken = default
    );

    // Used to roll back a new login when the employee row or the email cannot be saved.
    Task<Result> DeleteAccountAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    );
}

// The login ID, and the password if one was given. TemporaryPassword is null when no password was set.
public sealed record IssuedAccount(string IdentityUserId, string? TemporaryPassword);

// The login ID, plus whether the person must replace their password first.
public sealed record SignInCheck(string IdentityUserId, bool MustChangePassword);
