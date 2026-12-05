using LeaveFlow.Application.DTOs.Employees;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface IAdminEmployeeService
{
    Task<Result<IReadOnlyList<AdminEmployeeResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    // Returns the new employee with a temporary password, shown to the admin once.
    Task<Result<RegisteredEmployeeResponse>> RegisterAsync(
        SaveEmployeeRequest request,
        CancellationToken cancellationToken = default
    );

    Task<Result> UpdateAsync(
        int employeeId,
        SaveEmployeeRequest request,
        CancellationToken cancellationToken = default
    );

    // Gives the person a new temporary password, shown to the admin once.
    Task<Result<TemporaryPasswordResponse>> ResetPasswordAsync(
        int employeeId,
        CancellationToken cancellationToken = default
    );
}
