using LeaveFlow.API.Extensions;
using LeaveFlow.Application.Constants;
using LeaveFlow.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.API.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize]
public sealed class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentEmployee(CancellationToken cancellationToken)
    {
        var result = await _employeeService.GetCurrentEmployeeAsync(cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("team")]
    [Authorize(Roles = RoleConstants.Manager)]
    public async Task<IActionResult> GetTeamMembers(CancellationToken cancellationToken)
    {
        var result = await _employeeService.GetTeamMembersAsync(cancellationToken);

        return result.ToActionResult();
    }
}
