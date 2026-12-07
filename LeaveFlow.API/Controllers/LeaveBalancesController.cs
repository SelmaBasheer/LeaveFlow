using LeaveFlow.API.Extensions;
using LeaveFlow.Application.Constants;
using LeaveFlow.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.API.Controllers;

[ApiController]
[Route("api/leave-balances")]
[Authorize(Roles = $"{RoleConstants.Employee},{RoleConstants.Manager}")]
public sealed class LeaveBalancesController : ControllerBase
{
    private readonly ILeaveBalanceService _leaveBalanceService;

    public LeaveBalancesController(ILeaveBalanceService leaveBalanceService)
    {
        _leaveBalanceService = leaveBalanceService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var result = await _leaveBalanceService.GetMyBalancesAsync(cancellationToken);

        return result.ToActionResult();
    }
}
