using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;

namespace LeaveFlow.Application.Interfaces.Services;

public interface ICurrentEmployeeService
{
    Task<Result<Employee>> GetCurrentEmployeeAsync(CancellationToken cancellationToken = default);
}
