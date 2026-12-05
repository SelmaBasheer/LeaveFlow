using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.DTOs.Employees;

public sealed record AdminEmployeeResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    int? ManagerId,
    string? ManagerName,
    EmployeeRole Role
);
