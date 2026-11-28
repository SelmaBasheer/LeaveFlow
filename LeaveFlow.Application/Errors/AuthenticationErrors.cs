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
}
