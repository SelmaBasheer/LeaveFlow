using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.DTOs.Auth;

// What the frontend needs after sign-in. MustChangePassword sends the person to the change-password screen first.
public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string FirstName,
    string LastName,
    string Email,
    EmployeeRole Role,
    bool MustChangePassword
);
