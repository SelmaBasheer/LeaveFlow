namespace LeaveFlow.Application.DTOs.Employees;

// Returned once when an admin adds a person. The temporary password is never shown again.
public sealed record RegisteredEmployeeResponse(
    AdminEmployeeResponse Employee,
    string TemporaryPassword
);
