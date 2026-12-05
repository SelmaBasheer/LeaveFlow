using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LeaveFlow.Application.Interfaces.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace LeaveFlow.Infrastructure.Identity;

// Signs the login token. The application decides who gets a token; this class only signs it.
public sealed class JwtTokenService : ITokenService
{
    // The API reads roles from this claim name. Set the same name in the API's token validation.
    public const string RoleClaimName = "role";

    // Present only while the user must choose a new password. The API blocks everything else.
    public const string MustChangePasswordClaimName = "must_change_password";

    private readonly JwtOptions _options;
    private readonly SigningCredentials _credentials;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;

        var keyBytes = Encoding.UTF8.GetBytes(_options.SigningKey);

        // HMAC-SHA256 needs a key of at least 32 bytes. A shorter key is weak, so refuse to start.
        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException("Jwt:SigningKey must be at least 32 bytes long.");
        }

        _credentials = new SigningCredentials(
            new SymmetricSecurityKey(keyBytes),
            SecurityAlgorithms.HmacSha256
        );
    }

    public TokenResult CreateToken(TokenRequest request)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(_options.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, request.IdentityUserId),
            new(JwtRegisteredClaimNames.Email, request.Email),
            new(JwtRegisteredClaimNames.GivenName, request.FirstName),
            new(JwtRegisteredClaimNames.FamilyName, request.LastName),
            // Invariant culture keeps the number the same on every machine, whatever the locale.
            new("employee_id", request.EmployeeId.ToString(CultureInfo.InvariantCulture)),
            new(RoleClaimName, request.Role.ToString()),
        };

        if (request.MustChangePassword)
        {
            claims.Add(new Claim(MustChangePasswordClaimName, "true"));
        }

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: _credentials
        );

        var encoded = new JwtSecurityTokenHandler().WriteToken(token);

        return new TokenResult(encoded, expires);
    }
}
