using LeaveFlow.Application.DTOs.Dashboard;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface ILeaveStatusService
{
    Task<Result<LeaveStatusResponse>> GetAsync(CancellationToken cancellationToken = default);
}
