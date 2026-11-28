using LeaveFlow.Domain.Entities;

namespace LeaveFlow.Application.Interfaces.Repositories;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Employee?> GetByKeycloakUserIdAsync(
        string keycloakUserId,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<Employee>> GetTeamMembersAsync(
        int managerId,
        CancellationToken cancellationToken = default
    );

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
