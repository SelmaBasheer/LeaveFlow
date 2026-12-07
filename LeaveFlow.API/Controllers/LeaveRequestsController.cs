using LeaveFlow.API.Extensions;
using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.LeaveRequests;
using LeaveFlow.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.API.Controllers;

[ApiController]
[Route("api/leave-requests")]
[Authorize]
public sealed class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveRequestService _leaveRequestService;

    public LeaveRequestsController(ILeaveRequestService leaveRequestService)
    {
        _leaveRequestService = leaveRequestService;
    }

    // Employees and managers both apply for leave.
    [HttpPost]
    [Authorize(Roles = $"{RoleConstants.Employee},{RoleConstants.Manager}")]
    public async Task<IActionResult> Apply(
        [FromBody] CreateLeaveRequest request,
        CancellationToken cancellationToken
    )
    {
        var result = await _leaveRequestService.ApplyAsync(request, cancellationToken);

        return result.ToCreatedResult();
    }

    [HttpGet("me")]
    [Authorize(Roles = $"{RoleConstants.Employee},{RoleConstants.Manager}")]
    public async Task<IActionResult> GetMyRequests(CancellationToken cancellationToken)
    {
        var result = await _leaveRequestService.GetMyRequestsAsync(cancellationToken);

        return result.ToActionResult();
    }

    // Managers see their direct reports. Admins also see requests from top-level managers.
    [HttpGet("team")]
    [Authorize(Roles = $"{RoleConstants.Manager},{RoleConstants.Admin}")]
    public async Task<IActionResult> GetTeamRequests(CancellationToken cancellationToken)
    {
        var result = await _leaveRequestService.GetTeamRequestsAsync(cancellationToken);

        return result.ToActionResult();
    }

    [HttpPatch("{id:int}/approve")]
    [Authorize(Roles = $"{RoleConstants.Manager},{RoleConstants.Admin}")]
    public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
    {
        var result = await _leaveRequestService.ApproveAsync(id, cancellationToken);

        return result.ToActionResult();
    }

    [HttpPatch("{id:int}/reject")]
    [Authorize(Roles = $"{RoleConstants.Manager},{RoleConstants.Admin}")]
    public async Task<IActionResult> Reject(int id, CancellationToken cancellationToken)
    {
        var result = await _leaveRequestService.RejectAsync(id, cancellationToken);

        return result.ToActionResult();
    }
}
