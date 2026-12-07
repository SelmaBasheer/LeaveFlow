using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Errors;

public static class PasswordSetErrors
{
    public static readonly Error InvalidLink = new(
        "PasswordSet.InvalidLink",
        "This link is invalid or has expired. Ask your administrator for a new one.",
        ErrorType.Unauthorized
    );
}
