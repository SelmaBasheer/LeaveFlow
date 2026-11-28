using LeaveFlow.Application.DTOs.Reports;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface ILeaveReportService
{
    Task<Result<LeaveReportResponse>> GetMyReportAsync(
        CancellationToken cancellationToken = default
    );

    Task<Result<IReadOnlyList<LeaveReportResponse>>> GetTeamReportAsync(
        CancellationToken cancellationToken = default
    );
}
