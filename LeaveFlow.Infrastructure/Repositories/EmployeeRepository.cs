using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Infrastructure.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly LeaveFlowDbContext _context;

    public EmployeeRepository(LeaveFlowDbContext context)
    {
        _context = context;
    }

    public async Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context
            .Employees.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Employee?> GetByKeycloakUserIdAsync(
        string keycloakUserId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .Employees.AsNoTracking()
            .FirstOrDefaultAsync(x => x.KeycloakUserId == keycloakUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<Employee>> GetTeamMembersAsync(
        int managerId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .Employees.AsNoTracking()
            .Where(x => x.ManagerId == managerId)
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Employees.AnyAsync(x => x.Id == id, cancellationToken);
    }
}
