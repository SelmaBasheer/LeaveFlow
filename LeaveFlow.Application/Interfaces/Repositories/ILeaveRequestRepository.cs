using LeaveFlow.Domain.Entities;

namespace LeaveFlow.Application.Interfaces.Repositories;

public interface ILeaveRequestRepository
{
    Task<LeaveRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LeaveRequest>> GetByEmployeeIdAsync(
        int employeeId,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<LeaveRequest>> GetByManagerIdAsync(
        int managerId,
        CancellationToken cancellationToken = default
    );

    Task<bool> HasOverlappingLeaveAsync(
        int employeeId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default
    );

    Task AddAsync(LeaveRequest leaveRequest, CancellationToken cancellationToken = default);
}
