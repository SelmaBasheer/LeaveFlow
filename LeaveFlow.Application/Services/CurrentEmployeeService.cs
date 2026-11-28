using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;

namespace LeaveFlow.Application.Services;

public sealed class CurrentEmployeeService : ICurrentEmployeeService
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmployeeRepository _employeeRepository;

    public CurrentEmployeeService(
        ICurrentUserService currentUserService,
        IEmployeeRepository employeeRepository
    )
    {
        _currentUserService = currentUserService;
        _employeeRepository = employeeRepository;
    }

    public async Task<Result<Employee>> GetCurrentEmployeeAsync(
        CancellationToken cancellationToken = default
    )
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Result<Employee>.Failure(AuthenticationErrors.Unauthenticated);
        }

        var userId = _currentUserService.UserId;

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<Employee>.Failure(AuthenticationErrors.InvalidUserIdentity);
        }

        var employee = await _employeeRepository.GetByKeycloakUserIdAsync(
            userId,
            cancellationToken
        );

        if (employee is null)
        {
            return Result<Employee>.Failure(AuthenticationErrors.EmployeeNotRegistered);
        }

        return Result<Employee>.Success(employee);
    }
}
