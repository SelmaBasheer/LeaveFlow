using LeaveFlow.API.Extensions;
using LeaveFlow.Application.DTOs.Auth;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IPasswordSetService _passwordSetService;

    public AuthController(
        IAuthService authService,
        ICurrentUserService currentUserService,
        IPasswordSetService passwordSetService
    )
    {
        _authService = authService;
        _currentUserService = currentUserService;
        _passwordSetService = passwordSetService;
    }

    // Anyone can try to sign in, so this endpoint does not require a token.
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken
    )
    {
        var result = await _authService.LoginAsync(request, cancellationToken);

        return result.ToActionResult();
    }

    // Only the signed-in person can change their own password. The ID comes from the token.
    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken
    )
    {
        var userId = _currentUserService.UserId;

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result.Failure(AuthenticationErrors.InvalidUserIdentity).ToActionResult();
        }

        var result = await _authService.ChangePasswordAsync(userId, request, cancellationToken);

        return result.ToActionResult();
    }

    // Used from the emailed link. Anonymous, because the person has no password yet.
    // The one-time token is the proof of identity.
    [HttpPost("set-password")]
    [AllowAnonymous]
    public async Task<IActionResult> SetPassword(
        [FromBody] SetPasswordRequest request,
        CancellationToken cancellationToken
    )
    {
        var result = await _passwordSetService.SetPasswordAsync(request, cancellationToken);

        return result.ToActionResult();
    }
}
