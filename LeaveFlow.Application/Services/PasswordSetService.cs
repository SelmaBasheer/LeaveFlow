using LeaveFlow.Application.DTOs.Auth;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Services;

// Runs when the person opens the emailed link and chooses a password.
public sealed class PasswordSetService : IPasswordSetService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IIdentityAccountService _identityAccountService;

    public PasswordSetService(
        IEmployeeRepository employeeRepository,
        IIdentityAccountService identityAccountService
    )
    {
        _employeeRepository = employeeRepository;
        _identityAccountService = identityAccountService;
    }

    public async Task<Result> SetPasswordAsync(
        SetPasswordRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(request.Token))
        {
            return Result.Failure(PasswordSetErrors.InvalidLink);
        }

        if (string.IsNullOrEmpty(request.NewPassword))
        {
            return Result.Failure(AuthenticationErrors.PasswordRequired);
        }

        var email = (request.Email ?? string.Empty).Trim();

        var employee = await _employeeRepository.GetTrackedByEmailAsync(email, cancellationToken);

        // Same message whether the email is unknown or the link is wrong, so the response
        // does not reveal which email addresses exist.
        if (employee is null)
        {
            return Result.Failure(PasswordSetErrors.InvalidLink);
        }

        return await _identityAccountService.SetPasswordAsync(
            employee.IdentityUserId,
            request.Token,
            request.NewPassword,
            cancellationToken
        );
    }
}
