using LeaveFlow.Application.DTOs.Employees;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface IEmployeeService
{
    Task<Result<EmployeeResponse>> GetCurrentEmployeeAsync(
        CancellationToken cancellationToken = default
    );

    Task<Result<IReadOnlyList<EmployeeResponse>>> GetTeamMembersAsync(
        CancellationToken cancellationToken = default
    );
}
