using System.Data;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Infrastructure.Persistence;

public sealed class LeaveFlowDbContext : DbContext, IUnitOfWork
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LeaveFlowDbContext).Assembly);

        LeaveTypeSeed.Seed(modelBuilder);
    }
}
