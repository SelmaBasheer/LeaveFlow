using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Infrastructure.Email;
using LeaveFlow.Infrastructure.Identity;
using LeaveFlow.Infrastructure.Persistence;
using LeaveFlow.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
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

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                // Passwords chosen by people must meet these rules. Generated passwords meet them too.
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // The email is the username, so each address can belong to only one login.
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<LeaveFlowDbContext>();

        services.AddScoped<IIdentityAccountService, IdentityAccountService>();
        services.AddScoped<ITokenService, JwtTokenService>();

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();

        services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();

        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<LeaveFlowDbContext>()
        );

        services.AddHttpClient<IEmailSender, BrevoEmailSender>(client =>
            client.BaseAddress = new Uri("https://api.brevo.com/")
        );

        services.AddScoped<IFrontendLinkBuilder, FrontendLinkBuilder>();

        return services;
    }
}
