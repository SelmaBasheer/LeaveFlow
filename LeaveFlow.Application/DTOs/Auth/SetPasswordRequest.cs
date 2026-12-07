namespace LeaveFlow.Application.DTOs.Auth;

public sealed record SetPasswordRequest(string Email, string Token, string NewPassword);
