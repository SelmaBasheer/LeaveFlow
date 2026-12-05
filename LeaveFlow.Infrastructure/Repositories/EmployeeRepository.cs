using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;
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
            .Include(x => x.Manager)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Employee?> GetByIdentityUserIdAsync(
        string identityUserId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .Employees.AsNoTracking()
            .Include(x => x.Manager)
            .FirstOrDefaultAsync(x => x.IdentityUserId == identityUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<Employee>> GetTeamMembersAsync(
        int managerId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .Employees.AsNoTracking()
            .Include(x => x.Manager)
            .Where(x => x.ManagerId == managerId)
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .Employees.AsNoTracking()
            .Include(x => x.Manager)
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ToListAsync(cancellationToken);
    }

    // Tracked reads skip the Manager include: updates change only the ManagerId foreign key.
    public async Task<Employee?> GetTrackedByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Employees.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Employee?> GetTrackedByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Employees.FirstOrDefaultAsync(
            x => x.Email == email,
            cancellationToken
        );
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Employees.AnyAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsWithRoleAsync(
        EmployeeRole role,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Employees.AnyAsync(x => x.Role == role, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        int? excludeId = null,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Employees.AnyAsync(
            x => x.Email == email && (excludeId == null || x.Id != excludeId),
            cancellationToken
        );
    }

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await _context.Employees.AddAsync(employee, cancellationToken);
    }
}
