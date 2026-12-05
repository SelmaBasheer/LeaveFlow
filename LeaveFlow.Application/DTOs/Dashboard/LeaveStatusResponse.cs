namespace LeaveFlow.Application.DTOs.Dashboard;

// One approved leave in the window shown on the dashboard.
public sealed record LeaveStatusItem(
    int EmployeeId,
    string EmployeeName,
    string LeaveTypeName,
    DateOnly StartDate,
    DateOnly EndDate,
    int TotalDays
);

// Who is away today, and who has approved leave starting in the next UpcomingWindowDays days.
public sealed record LeaveStatusResponse(
    IReadOnlyList<LeaveStatusItem> OnLeaveNow,
    IReadOnlyList<LeaveStatusItem> Upcoming,
    int UpcomingWindowDays
);
