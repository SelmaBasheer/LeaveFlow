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

    public static readonly Error InvalidIdentityUserId = Error.Validation(
        "Employee.InvalidIdentityUserId",
        "A valid login account ID is required."
    );

    public static readonly Error AlreadyExists = Error.Conflict(
        "Employee.AlreadyExists",
        "The employee already exists."
    );

    public static readonly Error EmailAlreadyRegistered = Error.Conflict(
        "Employee.EmailAlreadyRegistered",
        "An employee with this email address is already registered."
    );

    public static readonly Error InvalidManager = Error.Validation(
        "Employee.InvalidManager",
        "The selected manager does not exist."
    );

    public static readonly Error SelfManager = Error.Validation(
        "Employee.SelfManager",
        "An employee cannot be their own manager."
    );

    public static readonly Error ManagerCycle = Error.Validation(
        "Employee.ManagerCycle",
        "This manager assignment would create a reporting loop."
    );

    public static readonly Error ManagerNotManager = Error.Validation(
        "Employee.ManagerNotManager",
        "The selected manager must have the manager or admin role."
    );

    public static readonly Error InvalidRole = Error.Validation(
        "Employee.InvalidRole",
        "The selected role is not valid."
    );

    public static readonly Error AccountCreationFailed = Error.Failure(
        "Employee.AccountCreationFailed",
        "The sign-in account could not be created. Please try again."
    );

    public static readonly Error UnauthorizedAccess = Error.Forbidden(
        "Employee.UnauthorizedAccess",
        "You are not authorized to access this employee."
    );
}
