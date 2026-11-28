using LeaveFlow.Application.DTOs.LeaveTypes;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Services;

public sealed class LeaveTypeService : ILeaveTypeService
{
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly ICurrentEmployeeService _currentEmployeeService;

    public LeaveTypeService(
        ILeaveTypeRepository leaveTypeRepository,
        ICurrentEmployeeService currentEmployeeService
    )
    {
        _leaveTypeRepository = leaveTypeRepository;
        _currentEmployeeService = currentEmployeeService;
    }

    public async Task<Result<IReadOnlyList<LeaveTypeResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<IReadOnlyList<LeaveTypeResponse>>.Failure(employeeResult.Error);
        }

        var leaveTypes = await _leaveTypeRepository.GetAllAsync(cancellationToken);

        var response = leaveTypes
            .Select(x => new LeaveTypeResponse(x.Id, x.Name, x.Description))
            .ToList();

        return Result<IReadOnlyList<LeaveTypeResponse>>.Success(response);
    }
}
