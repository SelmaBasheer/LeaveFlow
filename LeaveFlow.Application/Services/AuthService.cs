using LeaveFlow.Application.DTOs.Auth;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IIdentityAccountService _identityAccountService;
    private readonly ITokenService _tokenService;

    public AuthService(
        IEmployeeRepository employeeRepository,
        IIdentityAccountService identityAccountService,
        ITokenService tokenService
    )
    {
        _employeeRepository = employeeRepository;
        _identityAccountService = identityAccountService;
        _tokenService = tokenService;
    }

    public async Task<Result<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var email = (request.Email ?? string.Empty).Trim();
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return Result<LoginResponse>.Failure(AuthenticationErrors.InvalidCredentials);
        }

        var checkResult = await _identityAccountService.ValidateCredentialsAsync(
            email,
            password,
            cancellationToken
        );

        if (checkResult.IsFailure)
        {
            return Result<LoginResponse>.Failure(checkResult.Error);
        }

        var check = checkResult.Value;

        var employee = await _employeeRepository.GetByIdentityUserIdAsync(
            check.IdentityUserId,
            cancellationToken
        );

        if (employee is null)
        {
            return Result<LoginResponse>.Failure(AuthenticationErrors.EmployeeNotRegistered);
        }

        // The role comes from the employee row, so a role change applies at the next sign-in.
        var token = _tokenService.CreateToken(
            new TokenRequest(
                employee.Id,
                employee.IdentityUserId,
                employee.Email,
                employee.FirstName,
                employee.LastName,
                employee.Role,
                check.MustChangePassword
            )
        );

        return Result<LoginResponse>.Success(
            new LoginResponse(
                token.AccessToken,
                token.ExpiresAtUtc,
                employee.FirstName,
                employee.LastName,
                employee.Email,
                employee.Role,
                check.MustChangePassword
            )
        );
    }

    public async Task<Result> ChangePasswordAsync(
        string identityUserId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword))
        {
            return Result.Failure(AuthenticationErrors.PasswordRequired);
        }

        return await _identityAccountService.ChangePasswordAsync(
            identityUserId,
            request.CurrentPassword ?? string.Empty,
            request.NewPassword,
            cancellationToken
        );
    }
}
