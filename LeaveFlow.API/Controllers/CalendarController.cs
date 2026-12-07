using LeaveFlow.API.Extensions;
using LeaveFlow.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.API.Controllers;

[ApiController]
[Route("api/calendar")]
[Authorize]
public sealed class CalendarController : ControllerBase
{
    private readonly ICalendarService _calendarService;

    public CalendarController(ICalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    [HttpGet("leaves")]
    public async Task<IActionResult> GetLeaves(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken cancellationToken
    )
    {
        var result = await _calendarService.GetMonthAsync(year, month, cancellationToken);

        return result.ToActionResult();
    }
}
