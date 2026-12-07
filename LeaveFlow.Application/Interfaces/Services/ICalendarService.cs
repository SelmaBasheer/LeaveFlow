using LeaveFlow.Application.DTOs.Calendar;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface ICalendarService
{
    Task<Result<IReadOnlyList<CalendarLeaveResponse>>> GetMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default
    );
}
