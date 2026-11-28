using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.DTOs.LeaveRequests;

public sealed record LeaveRequestResponse(
    int Id,
    int EmployeeId,
    string EmployeeName,
    int LeaveTypeId,
    string LeaveTypeName,
    DateOnly StartDate,
    DateOnly EndDate,
    int TotalDays,
    string Reason,
    LeaveStatus Status,
    DateTime AppliedAt,
    int? ReviewedById,
    string? ReviewedByName,
    DateTime? ReviewedAt
);
