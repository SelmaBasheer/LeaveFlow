using LeaveFlow.Application.DTOs.Admin;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface IAdminDashboardService
{
    Task<Result<AdminDashboardResponse>> GetAsync(CancellationToken cancellationToken = default);
}
