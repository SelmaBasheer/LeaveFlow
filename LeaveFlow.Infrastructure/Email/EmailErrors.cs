using LeaveFlow.Domain.Common;

namespace LeaveFlow.Infrastructure.Email;

public static class EmailErrors
{
    public static readonly Error DeliveryFailed = new(
        "Email.DeliveryFailed",
        "The email could not be sent. Try again in a few minutes.",
        ErrorType.Failure
    );

    public static readonly Error NotConfigured = new(
        "Email.NotConfigured",
        "Email is not configured on the server.",
        ErrorType.Failure
    );
}
