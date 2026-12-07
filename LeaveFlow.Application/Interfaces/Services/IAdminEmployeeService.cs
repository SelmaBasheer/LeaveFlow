using LeaveFlow.Application.DTOs.Employees;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface IAdminEmployeeService
{
    Task<Result<IReadOnlyList<AdminEmployeeResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Result<AdminEmployeeResponse>> RegisterAsync(
        SaveEmployeeRequest request,
        CancellationToken cancellationToken = default
    );

    Task<Result> UpdateAsync(
        int employeeId,
        SaveEmployeeRequest request,
        CancellationToken cancellationToken = default
    );

    // Removes the current password and emails a new set-password link.
    Task<Result> ResetPasswordAsync(int employeeId, CancellationToken cancellationToken = default);
}
