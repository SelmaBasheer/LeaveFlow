using LeaveFlow.API.Extensions;
using LeaveFlow.Application.Constants;
using LeaveFlow.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.API.Controllers;

[ApiController]
[Route("api/reports/leaves")]
[Authorize]
public sealed class ReportsController : ControllerBase
{
    private readonly ILeaveReportService _leaveReportService;

    public ReportsController(ILeaveReportService leaveReportService)
    {
        _leaveReportService = leaveReportService;
    }

    [HttpGet("me")]
    [Authorize(Roles = RoleConstants.Employee)]
    public async Task<IActionResult> GetMyReport(CancellationToken cancellationToken)
    {
        var result = await _leaveReportService.GetMyReportAsync(cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("team")]
    [Authorize(Roles = RoleConstants.Manager)]
    public async Task<IActionResult> GetTeamReport(CancellationToken cancellationToken)
    {
        var result = await _leaveReportService.GetTeamReportAsync(cancellationToken);

        return result.ToActionResult();
    }
}
