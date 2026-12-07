using LeaveFlow.Application.DTOs.LeaveBalances;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface ILeaveBalanceService
{
    Task<Result<IReadOnlyList<LeaveBalanceResponse>>> GetMyBalancesAsync(
        CancellationToken cancellationToken = default
    );
}
