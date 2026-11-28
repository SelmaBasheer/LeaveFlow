using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.Reports;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.Services;

public sealed class LeaveReportService : ILeaveReportService
{
    private readonly ICurrentEmployeeService _currentEmployeeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveRequestRepository _leaveRequestRepository;

    public LeaveReportService(
        ICurrentEmployeeService currentEmployeeService,
        ICurrentUserService currentUserService,
        IEmployeeRepository employeeRepository,
        ILeaveRequestRepository leaveRequestRepository
    )
    {
        _currentEmployeeService = currentEmployeeService;
        _currentUserService = currentUserService;
        _employeeRepository = employeeRepository;
        _leaveRequestRepository = leaveRequestRepository;
    }

    public async Task<Result<LeaveReportResponse>> GetMyReportAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<LeaveReportResponse>.Failure(employeeResult.Error);
        }

        if (!_currentUserService.IsInRole(RoleConstants.Employee))
        {
            return Result<LeaveReportResponse>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var employee = employeeResult.Value;

        var leaveRequests = await _leaveRequestRepository.GetByEmployeeIdAsync(
            employee.Id,
            cancellationToken
        );

        var response = GenerateReport(employee, leaveRequests);

        return Result<LeaveReportResponse>.Success(response);
    }

    public async Task<Result<IReadOnlyList<LeaveReportResponse>>> GetTeamReportAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<IReadOnlyList<LeaveReportResponse>>.Failure(employeeResult.Error);
        }

        if (!_currentUserService.IsInRole(RoleConstants.Manager))
        {
            return Result<IReadOnlyList<LeaveReportResponse>>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var manager = employeeResult.Value;

        var teamMembers = await _employeeRepository.GetTeamMembersAsync(
            manager.Id,
            cancellationToken
        );

        var leaveRequests = await _leaveRequestRepository.GetByManagerIdAsync(
            manager.Id,
            cancellationToken
        );

        var requestsByEmployee = leaveRequests.ToLookup(x => x.EmployeeId);

        var response = teamMembers
            .Select(employee => GenerateReport(employee, requestsByEmployee[employee.Id]))
            .ToList();

        return Result<IReadOnlyList<LeaveReportResponse>>.Success(response);
    }

    private static LeaveReportResponse GenerateReport(
        Employee employee,
        IEnumerable<LeaveRequest> leaveRequests
    )
    {
        var requests = leaveRequests.ToList();

        return new LeaveReportResponse(
            employee.Id,
            $"{employee.FirstName} {employee.LastName}",
            requests.Count,
            requests.Count(x => x.Status == LeaveStatus.Pending),
            requests.Count(x => x.Status == LeaveStatus.Approved),
            requests.Count(x => x.Status == LeaveStatus.Rejected),
            requests.Where(x => x.Status == LeaveStatus.Approved).Sum(x => x.TotalDays)
        );
    }
}
