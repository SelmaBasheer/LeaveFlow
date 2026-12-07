using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.Admin;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.Services;

public sealed class AdminDashboardService : IAdminDashboardService
{
    private const int UpcomingWindowDays = 14;
    private const int UpcomingListSize = 10;

    private readonly ICurrentUserService _currentUserService;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveRequestRepository _leaveRequestRepository;

    public AdminDashboardService(
        ICurrentUserService currentUserService,
        IEmployeeRepository employeeRepository,
        ILeaveRequestRepository leaveRequestRepository
    )
    {
        _currentUserService = currentUserService;
        _employeeRepository = employeeRepository;
        _leaveRequestRepository = leaveRequestRepository;
    }

    public async Task<Result<AdminDashboardResponse>> GetAsync(
        CancellationToken cancellationToken = default
    )
    {
        if (!IsAdmin())
        {
            return Result<AdminDashboardResponse>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var employees = (await _employeeRepository.GetAllAsync(cancellationToken)).ToList();

        var requests = new List<LeaveRequest>();

        foreach (var employee in employees)
        {
            requests.AddRange(
                await _leaveRequestRepository.GetByEmployeeIdAsync(employee.Id, cancellationToken)
            );
        }

        // Rejected requests are ignored everywhere on this dashboard.
        var active = requests.Where(request => request.Status != LeaveStatus.Rejected).ToList();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var windowEnd = today.AddDays(UpcomingWindowDays);

        // Anything that is not approved yet is still waiting for a decision.
        var pendingRequests = active.Count(request => request.Status != LeaveStatus.Approved);

        var onLeaveToday = active
            .Where(request =>
                request.Status == LeaveStatus.Approved
                && request.StartDate <= today
                && request.EndDate >= today
            )
            .Select(request => request.EmployeeId)
            .Distinct()
            .Count();

        var upcoming = active
            .Where(request => request.StartDate >= today && request.StartDate <= windowEnd)
            .OrderBy(request => request.StartDate)
            .ThenBy(request => request.Employee.FirstName)
            .Take(UpcomingListSize)
            .Select(request => new UpcomingLeaveResponse(
                request.EmployeeId,
                $"{request.Employee.FirstName} {request.Employee.LastName}",
                request.LeaveType.Name,
                request.StartDate,
                request.EndDate,
                request.Status
            ))
            .ToList();

        var response = new AdminDashboardResponse(
            employees.Count,
            employees.Count(employee => employee.Role == EmployeeRole.Manager),
            pendingRequests,
            onLeaveToday,
            upcoming
        );

        return Result<AdminDashboardResponse>.Success(response);
    }

    private bool IsAdmin()
    {
        return _currentUserService.IsAuthenticated
            && _currentUserService.IsInRole(RoleConstants.Admin);
    }
}
