using LeaveFlow.Application.DTOs.Bootstrap;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface IAdminBootstrapService
{
    // Creates the first administrator when none exists. Does nothing once an admin exists.
    Task<Result> EnsureBootstrapAdminAsync(
        BootstrapAdminSettings settings,
        CancellationToken cancellationToken = default
    );
}
