using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.Employees;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;

namespace LeaveFlow.Application.Services;

public sealed class EmployeeService : IEmployeeService
{
    private readonly ICurrentEmployeeService _currentEmployeeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(
        ICurrentEmployeeService currentEmployeeService,
        ICurrentUserService currentUserService,
        IEmployeeRepository employeeRepository
    )
    {
        _currentEmployeeService = currentEmployeeService;
        _currentUserService = currentUserService;
        _employeeRepository = employeeRepository;
    }

    public async Task<Result<EmployeeResponse>> GetCurrentEmployeeAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<EmployeeResponse>.Failure(employeeResult.Error);
        }

        var response = MapToResponse(employeeResult.Value);

        return Result<EmployeeResponse>.Success(response);
    }

    public async Task<Result<IReadOnlyList<EmployeeResponse>>> GetTeamMembersAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<IReadOnlyList<EmployeeResponse>>.Failure(employeeResult.Error);
        }

        if (!_currentUserService.IsInRole(RoleConstants.Manager))
        {
            return Result<IReadOnlyList<EmployeeResponse>>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var manager = employeeResult.Value;

        var teamMembers = await _employeeRepository.GetTeamMembersAsync(
            manager.Id,
            cancellationToken
        );

        var response = teamMembers.Select(MapToResponse).ToList();

        return Result<IReadOnlyList<EmployeeResponse>>.Success(response);
    }

    private static EmployeeResponse MapToResponse(Employee employee)
    {
        return new EmployeeResponse(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.ManagerId
        );
    }
}
