using LeaveFlow.Domain.Common;

namespace LeaveFlow.Domain.Errors;

public static class LeaveTypeErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "LeaveType.NotFound",
        "The leave type was not found."
    );

    public static readonly Error InvalidName = Error.Validation(
        "LeaveType.InvalidName",
        "Leave type name is required or exceeds the allowed length."
    );

    public static readonly Error InvalidDescription = Error.Validation(
        "LeaveType.InvalidDescription",
        "Leave type description exceeds the allowed length."
    );

    public static readonly Error AlreadyExists = Error.Conflict(
        "LeaveType.AlreadyExists",
        "The leave type already exists."
    );
}
