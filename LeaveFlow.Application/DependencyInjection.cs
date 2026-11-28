using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICurrentEmployeeService, CurrentEmployeeService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<ILeaveTypeService, LeaveTypeService>();
        services.AddScoped<ILeaveRequestService, LeaveRequestService>();
        services.AddScoped<ILeaveReportService, LeaveReportService>();

        return services;
    }
}
