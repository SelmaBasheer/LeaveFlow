using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Errors;

public static class LeaveLimitErrors
{
    public static Error TooManyConsecutiveDays(int maxDays)
    {
        return new Error(
            "LeaveLimit.TooManyConsecutiveDays",
            $"This leave type allows at most {maxDays} days in one stretch.",
            ErrorType.Validation
        );
    }

    public static Error ExceedsAnnualEntitlement(int remainingDays)
    {
        return new Error(
            "LeaveLimit.ExceedsAnnualEntitlement",
            $"Only {remainingDays} day(s) of this leave type are left this year.",
            ErrorType.Validation
        );
    }
}
