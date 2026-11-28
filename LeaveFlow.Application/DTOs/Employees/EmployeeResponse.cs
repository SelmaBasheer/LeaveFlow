namespace LeaveFlow.Application.DTOs.Employees;

public sealed record EmployeeResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    int? ManagerId
);
