using LeaveFlow.Domain.Common;

namespace LeaveFlow.Domain.Errors;

public static class LeaveTypeLimitErrors
{
    public static readonly Error InvalidLimit = new(
        "LeaveType.InvalidLimit",
        "Limits must be positive numbers. Leave a limit empty for no limit.",
        ErrorType.Validation
    );
}
