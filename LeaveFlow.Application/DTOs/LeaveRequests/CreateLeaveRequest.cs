namespace LeaveFlow.Application.DTOs.LeaveRequests;

public sealed record CreateLeaveRequest(
    int LeaveTypeId,
    DateOnly StartDate,
    DateOnly EndDate,
    string Reason
);
