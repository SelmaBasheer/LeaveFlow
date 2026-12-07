using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICurrentEmployeeService, CurrentEmployeeService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IAdminEmployeeService, AdminEmployeeService>();
        services.AddScoped<ILeaveTypeService, LeaveTypeService>();
        services.AddScoped<ILeaveRequestService, LeaveRequestService>();
        services.AddScoped<ILeaveReportService, LeaveReportService>();
        services.AddScoped<ILeaveStatusService, LeaveStatusService>();
        services.AddScoped<IAdminBootstrapService, AdminBootstrapService>();
        services.AddScoped<IPasswordSetLinkService, PasswordSetLinkService>();
        services.AddScoped<IPasswordSetService, PasswordSetService>();
        services.AddScoped<ILeaveBalanceService, LeaveBalanceService>();
        services.AddScoped<ILeaveBalanceService, LeaveBalanceService>();
        services.AddScoped<ICalendarService, CalendarService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();

        return services;
    }
}
