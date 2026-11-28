using LeaveFlow.Domain.Common;

namespace LeaveFlow.Domain.Errors;

public static class EmployeeErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Employee.NotFound",
        "The employee was not found."
    );

    public static readonly Error InvalidFirstName = Error.Validation(
        "Employee.InvalidFirstName",
        "First name is required or exceeds the allowed length."
    );

    public static readonly Error InvalidLastName = Error.Validation(
        "Employee.InvalidLastName",
        "Last name is required or exceeds the allowed length."
    );

    public static readonly Error InvalidEmail = Error.Validation(
        "Employee.InvalidEmail",
        "A valid email address is required."
    );

    public static readonly Error InvalidKeycloakUserId = Error.Validation(
        "Employee.InvalidKeycloakUserId",
        "A valid Keycloak user ID is required."
    );

    public static readonly Error AlreadyExists = Error.Conflict(
        "Employee.AlreadyExists",
        "The employee already exists."
    );

    public static readonly Error UnauthorizedAccess = Error.Forbidden(
        "Employee.UnauthorizedAccess",
        "You are not authorized to access this employee."
    );
}
