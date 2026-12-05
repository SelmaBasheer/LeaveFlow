using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.DTOs.Employees;

// Used both to register a new person and to update an existing one.
// ManagerId is optional. Role defaults to Employee when it is not sent.
public sealed record SaveEmployeeRequest(
    string FirstName,
    string LastName,
    string Email,
    int? ManagerId,
    EmployeeRole Role = EmployeeRole.Employee
);
