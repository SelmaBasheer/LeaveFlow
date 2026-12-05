namespace LeaveFlow.Application.DTOs.Employees;

// Returned once when an admin resets a person's password.
public sealed record TemporaryPasswordResponse(string TemporaryPassword);
