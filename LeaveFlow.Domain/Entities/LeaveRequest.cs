using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Constants;
using LeaveFlow.Domain.Enums;
using LeaveFlow.Domain.Errors;

namespace LeaveFlow.Domain.Entities;

public class LeaveRequest
{
    public int Id { get; private set; }

    public int EmployeeId { get; private set; }

    public int LeaveTypeId { get; private set; }

    public DateOnly StartDate { get; private set; }

    public DateOnly EndDate { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public LeaveStatus Status { get; private set; }

    public DateTime AppliedAt { get; private set; }

    public int? ReviewedById { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    // Computed property
    public int TotalDays => EndDate.DayNumber - StartDate.DayNumber + 1;

    // Navigation properties
    public Employee Employee { get; private set; } = null!;

    public LeaveType LeaveType { get; private set; } = null!;

    public Employee? ReviewedBy { get; private set; }

    private LeaveRequest() { }

    private LeaveRequest(
        int employeeId,
        int leaveTypeId,
        DateOnly startDate,
        DateOnly endDate,
        string reason
    )
    {
        EmployeeId = employeeId;
        LeaveTypeId = leaveTypeId;
        StartDate = startDate;
        EndDate = endDate;
        Reason = reason;
        Status = LeaveStatus.Pending;
        AppliedAt = DateTime.UtcNow;
    }

    public static Result<LeaveRequest> Create(
        int employeeId,
        int leaveTypeId,
        DateOnly startDate,
        DateOnly endDate,
        string reason
    )
    {
        if (employeeId <= 0)
        {
            return Result<LeaveRequest>.Failure(LeaveRequestErrors.InvalidEmployee);
        }

        if (leaveTypeId <= 0)
        {
            return Result<LeaveRequest>.Failure(LeaveRequestErrors.InvalidLeaveType);
        }

        if (endDate < startDate)
        {
            return Result<LeaveRequest>.Failure(LeaveRequestErrors.InvalidDateRange);
        }

        if (
            string.IsNullOrWhiteSpace(reason)
            || reason.Trim().Length > DomainConstants.MaxLeaveReasonLength
        )
        {
            return Result<LeaveRequest>.Failure(LeaveRequestErrors.InvalidReason);
        }

        var leaveRequest = new LeaveRequest(
            employeeId,
            leaveTypeId,
            startDate,
            endDate,
            reason.Trim()
        );

        return Result<LeaveRequest>.Success(leaveRequest);
    }

    public Result Approve(int reviewerId)
    {
        return Review(reviewerId, LeaveStatus.Approved);
    }

    public Result Reject(int reviewerId)
    {
        return Review(reviewerId, LeaveStatus.Rejected);
    }

    private Result Review(int reviewerId, LeaveStatus status)
    {
        if (reviewerId <= 0)
        {
            return Result.Failure(LeaveRequestErrors.UnauthorizedReviewer);
        }

        if (reviewerId == EmployeeId)
        {
            return Result.Failure(LeaveRequestErrors.SelfApproval);
        }

        if (Status != LeaveStatus.Pending)
        {
            return Result.Failure(LeaveRequestErrors.AlreadyReviewed);
        }

        Status = status;
        ReviewedById = reviewerId;
        ReviewedAt = DateTime.UtcNow;

        return Result.Success();
    }
}
