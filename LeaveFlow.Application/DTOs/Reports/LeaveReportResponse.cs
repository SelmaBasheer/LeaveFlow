namespace LeaveFlow.Application.DTOs.Reports;

public sealed record LeaveReportResponse(
    int EmployeeId,
    string EmployeeName,
    int TotalRequests,
    int PendingRequests,
    int ApprovedRequests,
    int RejectedRequests,
    int TotalApprovedDays
);
