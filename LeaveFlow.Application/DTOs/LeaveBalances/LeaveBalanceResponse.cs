namespace LeaveFlow.Application.DTOs.LeaveBalances;

// Null entitlement or remaining days means the leave type has no yearly limit.
public sealed record LeaveBalanceResponse(
    int LeaveTypeId,
    string LeaveTypeName,
    int? Entitlement,
    int? MaxConsecutiveDays,
    int UsedDays,
    int? RemainingDays
);
