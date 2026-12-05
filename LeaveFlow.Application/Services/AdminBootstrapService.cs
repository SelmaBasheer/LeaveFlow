using LeaveFlow.Application.DTOs.Bootstrap;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.Services;

public sealed class AdminBootstrapService : IAdminBootstrapService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IIdentityAccountService _identityAccountService;
    private readonly IUnitOfWork _unitOfWork;

    public AdminBootstrapService(
        IEmployeeRepository employeeRepository,
        IIdentityAccountService identityAccountService,
        IUnitOfWork unitOfWork
    )
    {
        _employeeRepository = employeeRepository;
        _identityAccountService = identityAccountService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> EnsureBootstrapAdminAsync(
        BootstrapAdminSettings settings,
        CancellationToken cancellationToken = default
    )
    {
        // Nothing configured: the system runs without a bootstrap admin.
        if (string.IsNullOrWhiteSpace(settings.Email))
        {
            return Result.Success();
        }

        if (await _employeeRepository.ExistsWithRoleAsync(EmployeeRole.Admin, cancellationToken))
        {
            return Result.Success();
        }

        var email = settings.Email.Trim();

        // If the address already belongs to an employee, promote that person. Their login is kept.
        var existing = await _employeeRepository.GetTrackedByEmailAsync(email, cancellationToken);

        if (existing is not null)
        {
            var roleResult = existing.ChangeRole(EmployeeRole.Admin);

            if (roleResult.IsFailure)
            {
                return roleResult;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        if (string.IsNullOrWhiteSpace(settings.Password))
        {
            return Result.Failure(AuthenticationErrors.BootstrapPasswordMissing);
        }

        var accountResult = await _identityAccountService.CreateAccountAsync(
            email,
            settings.Password,
            cancellationToken
        );

        if (accountResult.IsFailure)
        {
            return Result.Failure(accountResult.Error);
        }

        var account = accountResult.Value;

        var registerResult = Employee.Register(
            settings.FirstName,
            settings.LastName,
            email,
            EmployeeRole.Admin,
            account.IdentityUserId
        );

        if (registerResult.IsFailure)
        {
            await _identityAccountService.DeleteAccountAsync(
                account.IdentityUserId,
                cancellationToken
            );

            return Result.Failure(registerResult.Error);
        }

        await _employeeRepository.AddAsync(registerResult.Value, cancellationToken);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await _identityAccountService.DeleteAccountAsync(
                account.IdentityUserId,
                cancellationToken
            );
            throw;
        }

        return Result.Success();
    }
}
