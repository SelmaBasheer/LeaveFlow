using LeaveFlow.Domain.Common;

namespace LeaveFlow.Domain.Errors;

public static class LeaveRequestErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "LeaveRequest.NotFound",
        "The leave request was not found."
    );

    public static readonly Error InvalidDateRange = Error.Validation(
        "LeaveRequest.InvalidDateRange",
        "End date cannot be earlier than start date."
    );

    public static readonly Error InvalidReason = Error.Validation(
        "LeaveRequest.InvalidReason",
        "Leave reason is required or exceeds the allowed length."
    );

    public static readonly Error InvalidEmployee = Error.Validation(
        "LeaveRequest.InvalidEmployee",
        "A valid employee ID is required."
    );

    public static readonly Error InvalidLeaveType = Error.Validation(
        "LeaveRequest.InvalidLeaveType",
        "A valid leave type ID is required."
    );

    public static readonly Error OverlappingLeave = Error.Conflict(
        "LeaveRequest.OverlappingLeave",
        "An overlapping leave request already exists."
    );

    public static readonly Error AlreadyReviewed = Error.Conflict(
        "LeaveRequest.AlreadyReviewed",
        "Only pending leave requests can be reviewed."
    );

    public static readonly Error UnauthorizedReviewer = Error.Forbidden(
        "LeaveRequest.UnauthorizedReviewer",
        "You are not authorized to review this leave request."
    );

    public static readonly Error SelfApproval = Error.Forbidden(
        "LeaveRequest.SelfApproval",
        "You cannot review your own leave request."
    );
}
