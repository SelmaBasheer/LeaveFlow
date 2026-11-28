using LeaveFlow.Application.DTOs.LeaveTypes;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface ILeaveTypeService
{
    Task<Result<IReadOnlyList<LeaveTypeResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default
    );
}
