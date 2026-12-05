using System.Data;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Infrastructure.Identity;
using LeaveFlow.Infrastructure.Persistence.Seed;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Infrastructure.Persistence;

// IdentityDbContext adds the sign-in tables (users, roles, claims) alongside the leave tables.
public sealed class LeaveFlowDbContext : IdentityDbContext<ApplicationUser>, IUnitOfWork
{
    public LeaveFlowDbContext(DbContextOptions<LeaveFlowDbContext> options)
        : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();

    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken = default
    )
    {
        var transaction = await Database.BeginTransactionAsync(isolationLevel, cancellationToken);

        return new UnitOfWorkTransaction(transaction);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identity's own table mapping must be created first, before our configurations.
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(LeaveFlowDbContext).Assembly);

        LeaveTypeSeed.Seed(builder);
    }
}
