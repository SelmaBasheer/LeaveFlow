namespace LeaveFlow.Application.DTOs.Bootstrap;

// Read from configuration (Bootstrap:AdminEmail, AdminFirstName, AdminLastName, AdminPassword).
// Used only when the system has no administrator yet, so it cannot be used to add admins later.
public sealed record BootstrapAdminSettings(
    string Email,
    string FirstName,
    string LastName,
    string Password
);
