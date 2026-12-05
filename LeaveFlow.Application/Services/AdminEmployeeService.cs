using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.Employees;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;
using LeaveFlow.Domain.Errors;

namespace LeaveFlow.Application.Services;

public sealed class AdminEmployeeService : IAdminEmployeeService
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IIdentityAccountService _identityAccountService;
    private readonly IUnitOfWork _unitOfWork;

    public AdminEmployeeService(
        ICurrentUserService currentUserService,
        IEmployeeRepository employeeRepository,
        IIdentityAccountService identityAccountService,
        IUnitOfWork unitOfWork
    )
    {
        _currentUserService = currentUserService;
        _employeeRepository = employeeRepository;
        _identityAccountService = identityAccountService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<AdminEmployeeResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        if (!IsAdmin())
        {
            return Result<IReadOnlyList<AdminEmployeeResponse>>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var employees = await _employeeRepository.GetAllAsync(cancellationToken);

        var response = employees.Select(MapToResponse).ToList();

        return Result<IReadOnlyList<AdminEmployeeResponse>>.Success(response);
    }

    // Order: cheap checks first, then the login, then the employee row.
    // If the employee row cannot be saved, the new login is deleted so nothing is left half-created.
    public async Task<Result<RegisteredEmployeeResponse>> RegisterAsync(
        SaveEmployeeRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (!IsAdmin())
        {
            return Result<RegisteredEmployeeResponse>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var email = (request.Email ?? string.Empty).Trim();

        if (await _employeeRepository.ExistsByEmailAsync(email, null, cancellationToken))
        {
            return Result<RegisteredEmployeeResponse>.Failure(
                EmployeeErrors.EmailAlreadyRegistered
            );
        }

        var managerValidation = await ValidateManagerAsync(
            null,
            request.ManagerId,
            cancellationToken
        );

        if (managerValidation.IsFailure)
        {
            return Result<RegisteredEmployeeResponse>.Failure(managerValidation.Error);
        }

        var accountResult = await _identityAccountService.CreateAccountAsync(
            email,
            null,
            cancellationToken
        );

        if (accountResult.IsFailure)
        {
            return Result<RegisteredEmployeeResponse>.Failure(accountResult.Error);
        }

        var account = accountResult.Value;

        var employeeResult = Employee.Register(
            request.FirstName,
            request.LastName,
            email,
            request.Role,
            account.IdentityUserId,
            request.ManagerId
        );

        if (employeeResult.IsFailure)
        {
            // Invalid details: remove the login that was just created.
            await _identityAccountService.DeleteAccountAsync(
                account.IdentityUserId,
                cancellationToken
            );

            return Result<RegisteredEmployeeResponse>.Failure(employeeResult.Error);
        }

        var employee = employeeResult.Value;

        await _employeeRepository.AddAsync(employee, cancellationToken);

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

        // Reload so the manager name is populated for the response.
        var saved = await _employeeRepository.GetByIdAsync(employee.Id, cancellationToken);

        return saved is null
            ? Result<RegisteredEmployeeResponse>.Failure(EmployeeErrors.NotFound)
            : Result<RegisteredEmployeeResponse>.Success(
                new RegisteredEmployeeResponse(MapToResponse(saved), account.TemporaryPassword)
            );
    }

    public async Task<Result> UpdateAsync(
        int employeeId,
        SaveEmployeeRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (!IsAdmin())
        {
            return Result.Failure(AuthenticationErrors.InsufficientPermissions);
        }

        var employee = await _employeeRepository.GetTrackedByIdAsync(employeeId, cancellationToken);

        if (employee is null)
        {
            return Result.Failure(EmployeeErrors.NotFound);
        }

        var previousEmail = employee.Email;
        var email = (request.Email ?? string.Empty).Trim();

        var detailsResult = employee.UpdateDetails(request.FirstName, request.LastName, email);

        if (detailsResult.IsFailure)
        {
            return detailsResult;
        }

        if (
            await _employeeRepository.ExistsByEmailAsync(
                employee.Email,
                employeeId,
                cancellationToken
            )
        )
        {
            return Result.Failure(EmployeeErrors.EmailAlreadyRegistered);
        }

        var managerValidation = await ValidateManagerAsync(
            employeeId,
            request.ManagerId,
            cancellationToken
        );

        if (managerValidation.IsFailure)
        {
            return managerValidation;
        }

        var assignResult = employee.AssignManager(request.ManagerId);

        if (assignResult.IsFailure)
        {
            return assignResult;
        }

        var roleResult = employee.ChangeRole(request.Role);

        if (roleResult.IsFailure)
        {
            return roleResult;
        }

        // The login must use the same email, so the person signs in with the new address.
        // Role needs no login change: the token is built from the employee row.
        if (!string.Equals(previousEmail, employee.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailResult = await _identityAccountService.UpdateEmailAsync(
                employee.IdentityUserId,
                employee.Email,
                cancellationToken
            );

            if (emailResult.IsFailure)
            {
                return emailResult;
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<TemporaryPasswordResponse>> ResetPasswordAsync(
        int employeeId,
        CancellationToken cancellationToken = default
    )
    {
        if (!IsAdmin())
        {
            return Result<TemporaryPasswordResponse>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var employee = await _employeeRepository.GetByIdAsync(employeeId, cancellationToken);

        if (employee is null)
        {
            return Result<TemporaryPasswordResponse>.Failure(EmployeeErrors.NotFound);
        }

        var accountResult = await _identityAccountService.ResetTemporaryPasswordAsync(
            employee.IdentityUserId,
            cancellationToken
        );

        if (accountResult.IsFailure)
        {
            return Result<TemporaryPasswordResponse>.Failure(accountResult.Error);
        }

        return Result<TemporaryPasswordResponse>.Success(
            new TemporaryPasswordResponse(accountResult.Value.TemporaryPassword)
        );
    }

    // Checks the chosen manager. A manager must exist, must hold the manager or admin role,
    // and must not sit below the employee, because that would create a reporting loop.
    // employeeId is null for a new person, who cannot appear above anyone yet.
    private async Task<Result> ValidateManagerAsync(
        int? employeeId,
        int? managerId,
        CancellationToken cancellationToken
    )
    {
        if (managerId is null)
        {
            return Result.Success();
        }

        if (managerId == employeeId)
        {
            return Result.Failure(EmployeeErrors.SelfManager);
        }

        var visited = new HashSet<int>();
        int? currentId = managerId;

        while (currentId is int id && visited.Add(id))
        {
            if (employeeId is int self && id == self)
            {
                return Result.Failure(EmployeeErrors.ManagerCycle);
            }

            var current = await _employeeRepository.GetByIdAsync(id, cancellationToken);

            if (current is null)
            {
                return Result.Failure(EmployeeErrors.InvalidManager);
            }

            // Only the first manager in the chain needs the role check: it is the one who approves.
            if (id == managerId && current.Role == EmployeeRole.Employee)
            {
                return Result.Failure(EmployeeErrors.ManagerNotManager);
            }

            currentId = current.ManagerId;
        }

        return Result.Success();
    }

    private bool IsAdmin()
    {
        return _currentUserService.IsAuthenticated
            && _currentUserService.IsInRole(RoleConstants.Admin);
    }

    private static AdminEmployeeResponse MapToResponse(Employee employee)
    {
        return new AdminEmployeeResponse(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.ManagerId,
            employee.Manager is null
                ? null
                : $"{employee.Manager.FirstName} {employee.Manager.LastName}",
            employee.Role
        );
    }
}
