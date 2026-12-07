using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.DTOs.Calendar;

public sealed record CalendarLeaveResponse(
    int EmployeeId,
    string EmployeeName,
    int LeaveTypeId,
    string LeaveTypeName,
    DateOnly StartDate,
    DateOnly EndDate,
    LeaveStatus Status,
    int TotalDays
);
