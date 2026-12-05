using LeaveFlow.API.Extensions;
using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.Employees;
using LeaveFlow.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.API.Controllers;

// Admin-only: create employees and managers, set their role and manager, and reset passwords.
[ApiController]
[Route("api/admin/employees")]
[Authorize(Roles = RoleConstants.Admin)]
public sealed class AdminEmployeesController : ControllerBase
{
    private readonly IAdminEmployeeService _adminEmployeeService;

    public AdminEmployeesController(IAdminEmployeeService adminEmployeeService)
    {
        _adminEmployeeService = adminEmployeeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _adminEmployeeService.GetAllAsync(cancellationToken);

        return result.ToActionResult();
    }

    // The response includes the temporary password. The admin must pass it on; it is not shown again.
    [HttpPost]
    public async Task<IActionResult> Register(
        [FromBody] SaveEmployeeRequest request,
        CancellationToken cancellationToken
    )
    {
        var result = await _adminEmployeeService.RegisterAsync(request, cancellationToken);

        return result.ToCreatedResult();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SaveEmployeeRequest request,
        CancellationToken cancellationToken
    )
    {
        var result = await _adminEmployeeService.UpdateAsync(id, request, cancellationToken);

        return result.ToActionResult();
    }

    // Gives the person a new temporary password. Used when someone forgets theirs.
    [HttpPost("{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id, CancellationToken cancellationToken)
    {
        var result = await _adminEmployeeService.ResetPasswordAsync(id, cancellationToken);

        return result.ToActionResult();
    }
}
