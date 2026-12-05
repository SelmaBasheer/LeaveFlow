using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.Interfaces.Services;

// Creates the signed token the API accepts after a successful sign-in.
// The implementation lives in Infrastructure, so this layer never handles signing keys.
public interface ITokenService
{
    TokenResult CreateToken(TokenRequest request);
}

// What the token needs to say about the person. The role comes from the employee row.
public sealed record TokenRequest(
    int EmployeeId,
    string IdentityUserId,
    string Email,
    string FirstName,
    string LastName,
    EmployeeRole Role,
    bool MustChangePassword = false
);

public sealed record TokenResult(string AccessToken, DateTime ExpiresAtUtc);
