namespace LeaveFlow.Domain.Enums;

// The role a person has in the app. Admins set it, and the login token is built from it
// when the person signs in.
public enum EmployeeRole
{
    Employee = 1,
    Manager = 2,
    Admin = 3,
}
