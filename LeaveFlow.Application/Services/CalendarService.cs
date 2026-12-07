using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.Calendar;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.Services;

public sealed class CalendarService : ICalendarService
{
    private readonly ICurrentEmployeeService _currentEmployeeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public CalendarService(
        ICurrentEmployeeService currentEmployeeService,
        ICurrentUserService currentUserService,
        ILeaveRequestRepository leaveRequestRepository,
        IEmployeeRepository employeeRepository
    )
    {
        _currentEmployeeService = currentEmployeeService;
        _currentUserService = currentUserService;
        _leaveRequestRepository = leaveRequestRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<Result<IReadOnlyList<CalendarLeaveResponse>>> GetMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<IReadOnlyList<CalendarLeaveResponse>>.Failure(employeeResult.Error);
        }

        if (year < 2000 || year > 2100 || month < 1 || month > 12)
        {
            return Result<IReadOnlyList<CalendarLeaveResponse>>.Failure(
                CalendarErrors.InvalidMonth
            );
        }

        var viewer = employeeResult.Value;

        var monthStart = new DateOnly(year, month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var requests = await LoadVisibleRequestsAsync(viewer, cancellationToken);

        var items = requests
            .Where(request =>
                request.Status != LeaveStatus.Rejected
                && request.StartDate <= monthEnd
                && request.EndDate >= monthStart
            )
            .Select(request => new CalendarLeaveResponse(
                request.EmployeeId,
                $"{request.Employee.FirstName} {request.Employee.LastName}",
                request.LeaveTypeId,
                request.LeaveType.Name,
                request.StartDate,
                request.EndDate,
                request.Status,
                request.TotalDays
            ))
            .OrderBy(item => item.StartDate)
            .ThenBy(item => item.EmployeeName)
            .ToList();

        return Result<IReadOnlyList<CalendarLeaveResponse>>.Success(items);
    }

    // Employees see their own leave. Managers see their own and their direct reports'.
    // Admins see everyone's.
    private async Task<IReadOnlyList<LeaveRequest>> LoadVisibleRequestsAsync(
        Employee viewer,
        CancellationToken cancellationToken
    )
    {
        if (_currentUserService.IsInRole(RoleConstants.Admin))
        {
            var everyone = await _employeeRepository.GetAllAsync(cancellationToken);
            var all = new List<LeaveRequest>();

            foreach (var employee in everyone)
            {
                all.AddRange(
                    await _leaveRequestRepository.GetByEmployeeIdAsync(
                        employee.Id,
                        cancellationToken
                    )
                );
            }

            return all;
        }

        var own = await _leaveRequestRepository.GetByEmployeeIdAsync(viewer.Id, cancellationToken);

        if (!_currentUserService.IsInRole(RoleConstants.Manager))
        {
            return own.ToList();
        }

        var reports = await _leaveRequestRepository.GetByManagerIdAsync(
            viewer.Id,
            cancellationToken
        );

        return own.Concat(reports).ToList();
    }
}
