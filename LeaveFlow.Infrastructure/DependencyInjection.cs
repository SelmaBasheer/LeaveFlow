using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Infrastructure.Persistence;
using LeaveFlow.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString
    )
    {
        services.AddDbContext<LeaveFlowDbContext>(options =>
            options.UseSqlServer(connectionString)
        );

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();

        services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();

        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<LeaveFlowDbContext>()
        );

        return services;
    }
}
