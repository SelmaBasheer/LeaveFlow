using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Infrastructure.Repositories;

public sealed class LeaveTypeRepository : ILeaveTypeRepository
{
    private readonly LeaveFlowDbContext _context;

    public LeaveTypeRepository(LeaveFlowDbContext context)
    {
        _context = context;
    }

    public async Task<LeaveType?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .LeaveTypes.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<LeaveType>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .LeaveTypes.AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.LeaveTypes.AnyAsync(x => x.Id == id, cancellationToken);
    }
}
