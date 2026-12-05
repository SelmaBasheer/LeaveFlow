using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.Dashboard;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.Services;

public sealed class LeaveStatusService : ILeaveStatusService
{
    // How far ahead "upcoming" looks.
    public const int UpcomingWindowDays = 60;

    private readonly ICurrentEmployeeService _currentEmployeeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveRequestRepository _leaveRequestRepository;

    public LeaveStatusService(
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

    public async Task<Result<LeaveStatusResponse>> GetAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<LeaveStatusResponse>.Failure(employeeResult.Error);
        }

        var me = employeeResult.Value;

        // Scope: admins see everyone (null = no filter), managers see themselves and their
        // direct reports, and employees see only themselves.
        IReadOnlyCollection<int>? scope;

        if (_currentUserService.IsInRole(RoleConstants.Admin))
        {
            scope = null;
        }
        else if (_currentUserService.IsInRole(RoleConstants.Manager))
        {
            var team = await _employeeRepository.GetTeamMembersAsync(me.Id, cancellationToken);

            scope = team.Select(x => x.Id).Append(me.Id).Distinct().ToArray();
        }
        else
        {
            scope = new[] { me.Id };
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var windowEnd = today.AddDays(UpcomingWindowDays);

        // Only approved leave is shown here. Pending requests stay in the request lists.
        var requests = await _leaveRequestRepository.GetOverlappingAsync(
            scope,
            today,
            windowEnd,
            cancellationToken
        );

        var approved = requests.Where(x => x.Status == LeaveStatus.Approved).ToList();

        var onLeaveNow = approved
            .Where(x => x.StartDate <= today && x.EndDate >= today)
            .OrderBy(x => x.EndDate)
            .Select(ToItem)
            .ToList();

        var upcoming = approved
            .Where(x => x.StartDate > today && x.StartDate <= windowEnd)
            .OrderBy(x => x.StartDate)
            .Select(ToItem)
            .ToList();

        return Result<LeaveStatusResponse>.Success(
            new LeaveStatusResponse(onLeaveNow, upcoming, UpcomingWindowDays)
        );
    }

    private static LeaveStatusItem ToItem(LeaveRequest request)
    {
        return new LeaveStatusItem(
            request.EmployeeId,
            $"{request.Employee.FirstName} {request.Employee.LastName}",
            request.LeaveType.Name,
            request.StartDate,
            request.EndDate,
            request.TotalDays
        );
    }
}
