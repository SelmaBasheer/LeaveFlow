using System.Security.Cryptography;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Errors;
using Microsoft.AspNetCore.Identity;

namespace LeaveFlow.Infrastructure.Identity;

// Implements the account operations with ASP.NET Core Identity's UserManager.
public sealed class IdentityAccountService : IIdentityAccountService
{
    // Characters that are easy to read aloud: no I, O, l, 0 or 1.
    private const string UpperChars = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string LowerChars = "abcdefghijkmnopqrstuvwxyz";
    private const string DigitChars = "23456789";
    private const string SymbolChars = "!@#$%^&*-_=+?";
    private const int TemporaryPasswordLength = 14;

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
        var passwordToSet = password ?? GenerateTemporaryPassword();

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            // No verification email is sent in this version, so the address is trusted.
            EmailConfirmed = true,
            MustChangePassword = true,
        };

        var result = await _userManager.CreateAsync(user, passwordToSet);

        if (!result.Succeeded)
        {
            return Result<IssuedAccount>.Failure(MapError(result));
        }

        return Result<IssuedAccount>.Success(new IssuedAccount(user.Id, passwordToSet));
    }

    public async Task<Result<IssuedAccount>> ResetTemporaryPasswordAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByIdAsync(identityUserId);

        if (user is null)
        {
            return Result<IssuedAccount>.Failure(EmployeeErrors.NotFound);
        }

        var temporaryPassword = GenerateTemporaryPassword();

        // Remove the current password, then set the temporary one. No old password or token is needed.
        var removeResult = await _userManager.RemovePasswordAsync(user);

        if (!removeResult.Succeeded)
        {
            return Result<IssuedAccount>.Failure(MapError(removeResult));
        }

        var addResult = await _userManager.AddPasswordAsync(user, temporaryPassword);

        if (!addResult.Succeeded)
        {
            return Result<IssuedAccount>.Failure(MapError(addResult));
        }

        user.MustChangePassword = true;

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return Result<IssuedAccount>.Failure(MapError(updateResult));
        }

        return Result<IssuedAccount>.Success(new IssuedAccount(user.Id, temporaryPassword));
    }

    public async Task<Result<SignInCheck>> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByEmailAsync(email);

        // The same message for an unknown email and a wrong password, so the email cannot be probed.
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
            return Result.Failure(AuthenticationErrors.InvalidUserIdentity);
        }

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

        if (!result.Succeeded)
        {
            // "PasswordMismatch" means the current password was wrong.
            return result.Errors.Any(e => e.Code == "PasswordMismatch")
                ? Result.Failure(AuthenticationErrors.InvalidCurrentPassword)
                : Result.Failure(MapError(result));
        }

        // The person has chosen their own password, so the change-password prompt is no longer needed.
        user.MustChangePassword = false;

        var updateResult = await _userManager.UpdateAsync(user);

        return updateResult.Succeeded ? Result.Success() : Result.Failure(MapError(updateResult));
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

        // Identity stores a normalised copy of the email and username for lookups,
        // so both are set through UserManager rather than assigned directly.
        var emailResult = await _userManager.SetEmailAsync(user, email);

        if (!emailResult.Succeeded)
        {
            return Result.Failure(MapError(emailResult));
        }

        var userNameResult = await _userManager.SetUserNameAsync(user, email);

        if (!userNameResult.Succeeded)
        {
            return Result.Failure(MapError(userNameResult));
        }

        user.EmailConfirmed = true;

        var updateResult = await _userManager.UpdateAsync(user);

        return updateResult.Succeeded ? Result.Success() : Result.Failure(MapError(updateResult));
    }

    public async Task<Result> DeleteAccountAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userManager.FindByIdAsync(identityUserId);

        // Already gone: nothing left to remove.
        if (user is null)
        {
            return Result.Success();
        }

        var result = await _userManager.DeleteAsync(user);

        return result.Succeeded ? Result.Success() : Result.Failure(MapError(result));
    }

    // Builds a password that meets the default Identity rules: upper, lower, digit and symbol.
    private static string GenerateTemporaryPassword()
    {
        var allChars = UpperChars + LowerChars + DigitChars + SymbolChars;

        var chars = new List<char>
        {
            PickRandom(UpperChars),
            PickRandom(LowerChars),
            PickRandom(DigitChars),
            PickRandom(SymbolChars),
        };

        while (chars.Count < TemporaryPasswordLength)
        {
            chars.Add(PickRandom(allChars));
        }

        // Shuffle, so the required character types are not always at the start.
        for (var i = chars.Count - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(i + 1);

            (chars[i], chars[j]) = (chars[j], chars[i]);
        }

        return new string(chars.ToArray());
    }

    private static char PickRandom(string characters)
    {
        return characters[RandomNumberGenerator.GetInt32(characters.Length)];
    }

    // Password problems get a password error. Anything else is reported as a failed account operation.
    private static Error MapError(IdentityResult result)
    {
        return result.Errors.Any(e => e.Code.StartsWith("Password", StringComparison.Ordinal))
            ? AuthenticationErrors.WeakPassword
            : EmployeeErrors.AccountCreationFailed;
    }
}
