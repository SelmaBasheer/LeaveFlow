using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.Interfaces.Repositories;

public interface IEmployeeRepository
{
    // Read-only queries (no change tracking). Manager is included.
    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Employee?> GetByIdentityUserIdAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<Employee>> GetTeamMembersAsync(
        int managerId,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken = default);

    // Tracked queries, used when the caller will modify the entity and call SaveChanges.
    Task<Employee?> GetTrackedByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Employee?> GetTrackedByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    );

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsWithRoleAsync(
        EmployeeRole role,
        CancellationToken cancellationToken = default
    );

    // excludeId lets an update ignore the employee's own current email.
    Task<bool> ExistsByEmailAsync(
        string email,
        int? excludeId = null,
        CancellationToken cancellationToken = default
    );

    Task AddAsync(Employee employee, CancellationToken cancellationToken = default);
}
