using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

// The application's only view of sign-in accounts. The implementation uses ASP.NET Core Identity,
// so no service above this interface needs to know about Identity types.
public interface IIdentityAccountService
{
    // Creates a login for the email. Uses the given password, or generates a temporary one when null.
    Task<Result<IssuedAccount>> CreateAccountAsync(
        string email,
        string? password = null,
        CancellationToken cancellationToken = default
    );

    // Replaces the password with a new temporary one, for an admin reset.
    Task<Result<IssuedAccount>> ResetTemporaryPasswordAsync(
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

    // Used to roll back a new login when the employee row cannot be saved.
    Task<Result> DeleteAccountAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    );
}

// The login ID and the password the admin hands over.
public sealed record IssuedAccount(string IdentityUserId, string TemporaryPassword);

// The login ID, plus whether the person must replace their temporary password first.
public sealed record SignInCheck(string IdentityUserId, bool MustChangePassword);
