using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Errors;
using Microsoft.AspNetCore.Identity;

namespace LeaveFlow.Infrastructure.Identity;

public sealed class IdentityAccountService : IIdentityAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityAccountService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<IssuedAccount>> CreateAccountAsync(
        string email,
        string? password = null,
        CancellationToken cancellationToken = default
    )
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            // A bootstrap password must be changed on first sign-in. A link-based account chooses its password at once.
            MustChangePassword = password is not null,
        };

        var result = password is null
            ? await _userManager.CreateAsync(user)
            : await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            return Result<IssuedAccount>.Failure(MapError(result));
        }

        return Result<IssuedAccount>.Success(new IssuedAccount(user.Id, password));
    }

    public async Task<Result<string>> GeneratePasswordSetTokenAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByIdAsync(identityUserId);

        if (user is null)
        {
            return Result<string>.Failure(EmployeeErrors.NotFound);
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        return Result<string>.Success(token);
    }

    public async Task<Result> SetPasswordAsync(
        string identityUserId,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByIdAsync(identityUserId);

        if (user is null)
        {
            return Result.Failure(PasswordSetErrors.InvalidLink);
        }

        // Identity checks the token against the security stamp. Changing the password changes the stamp,
        // so the same link cannot be used twice.
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

        if (!result.Succeeded)
        {
            return Result.Failure(
                result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken))
                    ? PasswordSetErrors.InvalidLink
                    : MapError(result)
            );
        }

        user.MustChangePassword = false;
        await _userManager.UpdateAsync(user);

        return Result.Success();
    }

    public async Task<Result> ClearPasswordAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByIdAsync(identityUserId);

        if (user is null)
        {
            return Result.Failure(EmployeeErrors.NotFound);
        }

        var result = await _userManager.RemovePasswordAsync(user);

        return result.Succeeded ? Result.Success() : Result.Failure(MapError(result));
    }

    public async Task<Result<SignInCheck>> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByEmailAsync(email);

        // Same error for an unknown email and a wrong password, so the response does not reveal which emails exist.
        if (user is null || !await _userManager.CheckPasswordAsync(user, password))
        {
            return Result<SignInCheck>.Failure(AuthenticationErrors.InvalidCredentials);
        }

        return Result<SignInCheck>.Success(new SignInCheck(user.Id, user.MustChangePassword));
    }

    public async Task<Result> ChangePasswordAsync(
        string identityUserId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByIdAsync(identityUserId);

        if (user is null)
        {
            return Result.Failure(EmployeeErrors.NotFound);
        }

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

        if (!result.Succeeded)
        {
            return Result.Failure(
                result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch))
                    ? AuthenticationErrors.InvalidCurrentPassword
                    : MapError(result)
            );
        }

        user.MustChangePassword = false;
        await _userManager.UpdateAsync(user);

        return Result.Success();
    }

    public async Task<Result> UpdateEmailAsync(
        string identityUserId,
        string email,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByIdAsync(identityUserId);

        if (user is null)
        {
            return Result.Failure(EmployeeErrors.NotFound);
        }

        var emailResult = await _userManager.SetEmailAsync(user, email);

        if (!emailResult.Succeeded)
        {
            return Result.Failure(MapError(emailResult));
        }

        var nameResult = await _userManager.SetUserNameAsync(user, email);

        if (!nameResult.Succeeded)
        {
            return Result.Failure(MapError(nameResult));
        }

        var saveResult = await _userManager.UpdateAsync(user);

        return saveResult.Succeeded ? Result.Success() : Result.Failure(MapError(saveResult));
    }

    public async Task<Result> DeleteAccountAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByIdAsync(identityUserId);

        // Already gone counts as success, so a rollback can always run safely.
        if (user is null)
        {
            return Result.Success();
        }

        var result = await _userManager.DeleteAsync(user);

        return result.Succeeded ? Result.Success() : Result.Failure(MapError(result));
    }

    private static Error MapError(IdentityResult result)
    {
        var first = result.Errors.First();

        return first.Code.StartsWith("Password", StringComparison.Ordinal)
            ? AuthenticationErrors.WeakPassword
            : EmployeeErrors.AccountCreationFailed;
    }
}
