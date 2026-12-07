using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.DTOs.Admin;

public sealed record AdminDashboardResponse(
    int TotalEmployees,
    int TotalManagers,
    int PendingRequests,
    int OnLeaveToday,
    IReadOnlyList<UpcomingLeaveResponse> Upcoming
);

public sealed record UpcomingLeaveResponse(
    int EmployeeId,
    string EmployeeName,
    string LeaveTypeName,
    DateOnly StartDate,
    DateOnly EndDate,
    LeaveStatus Status
);
