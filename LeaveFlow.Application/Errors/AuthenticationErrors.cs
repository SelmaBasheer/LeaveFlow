using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Errors;

public static class AuthenticationErrors
{
    public static readonly Error Unauthenticated = Error.Unauthorized(
        "Authentication.Unauthenticated",
        "Authentication is required."
    );

    public static readonly Error InvalidUserIdentity = Error.Unauthorized(
        "Authentication.InvalidUserIdentity",
        "The authenticated user identity is invalid."
    );

    public static readonly Error EmployeeNotRegistered = Error.Forbidden(
        "Authentication.EmployeeNotRegistered",
        "The authenticated user is not registered as an employee."
    );

    public static readonly Error InsufficientPermissions = Error.Forbidden(
        "Authentication.InsufficientPermissions",
        "You do not have permission to perform this operation."
    );

    // Deliberately vague: the same message whether the email or the password is wrong.
    public static readonly Error InvalidCredentials = Error.Unauthorized(
        "Authentication.InvalidCredentials",
        "The email or password is incorrect."
    );

    public static readonly Error InvalidCurrentPassword = Error.Validation(
        "Authentication.InvalidCurrentPassword",
        "The current password is incorrect."
    );

    public static readonly Error PasswordRequired = Error.Validation(
        "Authentication.PasswordRequired",
        "A new password is required."
    );

    public static readonly Error WeakPassword = Error.Validation(
        "Authentication.WeakPassword",
        "The password does not meet the password rules."
    );

    public static readonly Error BootstrapPasswordMissing = Error.Validation(
        "Authentication.BootstrapPasswordMissing",
        "Bootstrap:AdminPassword must be set before the first administrator can be created."
    );
}
