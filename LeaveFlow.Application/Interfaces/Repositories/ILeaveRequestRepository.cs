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

    // Requests whose date range overlaps [fromDate, toDate]. Null employeeIds means all employees.
    Task<IReadOnlyList<LeaveRequest>> GetOverlappingAsync(
        IReadOnlyCollection<int>? employeeIds,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default
    );

    // Pending or approved requests that start in the given calendar year.
    // These are the requests that count against a yearly allowance.
    // Null employeeIds means all employees.
    Task<IReadOnlyList<LeaveRequest>> GetActiveInYearAsync(
        IReadOnlyCollection<int>? employeeIds,
        int year,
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
