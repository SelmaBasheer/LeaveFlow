using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;
using LeaveFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Infrastructure.Repositories;

public sealed class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly LeaveFlowDbContext _context;

    public LeaveRequestRepository(LeaveFlowDbContext context)
    {
        _context = context;
    }

    public async Task<LeaveRequest?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .LeaveRequests.AsTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<LeaveRequest>> GetByEmployeeIdAsync(
        int employeeId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .LeaveRequests.AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .Include(x => x.ReviewedBy)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.AppliedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LeaveRequest>> GetByManagerIdAsync(
        int managerId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .LeaveRequests.AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .Include(x => x.ReviewedBy)
            .Where(x => x.Employee.ManagerId == managerId)
            .OrderByDescending(x => x.AppliedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LeaveRequest>> GetOverlappingAsync(
        IReadOnlyCollection<int>? employeeIds,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default
    )
    {
        var query = _context
            .LeaveRequests.AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .Include(x => x.ReviewedBy)
            .Where(x => x.StartDate <= toDate && x.EndDate >= fromDate);

        if (employeeIds is not null)
        {
            var ids = employeeIds.ToArray();

            query = query.Where(x => ids.Contains(x.EmployeeId));
        }

        return await query.OrderByDescending(x => x.StartDate).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LeaveRequest>> GetActiveInYearAsync(
        IReadOnlyCollection<int>? employeeIds,
        int year,
        CancellationToken cancellationToken = default
    )
    {
        var yearStart = new DateOnly(year, 1, 1);
        var yearEnd = new DateOnly(year, 12, 31);

        var query = _context
            .LeaveRequests.AsNoTracking()
            .Where(x =>
                (x.Status == LeaveStatus.Pending || x.Status == LeaveStatus.Approved)
                && x.StartDate >= yearStart
                && x.StartDate <= yearEnd
            );

        if (employeeIds is not null)
        {
            var ids = employeeIds.ToArray();

            query = query.Where(x => ids.Contains(x.EmployeeId));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<bool> HasOverlappingLeaveAsync(
        int employeeId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.LeaveRequests.AnyAsync(
            x =>
                x.EmployeeId == employeeId
                && (x.Status == LeaveStatus.Pending || x.Status == LeaveStatus.Approved)
                && x.StartDate <= endDate
                && x.EndDate >= startDate,
            cancellationToken
        );
    }

    public async Task AddAsync(
        LeaveRequest leaveRequest,
        CancellationToken cancellationToken = default
    )
    {
        await _context.LeaveRequests.AddAsync(leaveRequest, cancellationToken);
    }
}
