using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Errors;

public static class CalendarErrors
{
    public static readonly Error InvalidMonth = new(
        "Calendar.InvalidMonth",
        "Choose a valid year and month.",
        ErrorType.Validation
    );
}
