namespace LeaveFlow.Application.Constants;

// These names must match the role names in the login token. The API checks them with [Authorize(Roles = ...)].
public static class RoleConstants
{
    public const string Employee = "Employee";

    public const string Manager = "Manager";

    public const string Admin = "Admin";
}
