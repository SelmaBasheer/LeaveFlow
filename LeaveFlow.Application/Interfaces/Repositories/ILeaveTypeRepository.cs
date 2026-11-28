using LeaveFlow.Domain.Entities;

namespace LeaveFlow.Application.Interfaces.Repositories;

public interface ILeaveTypeRepository
{
    Task<LeaveType?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LeaveType>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
