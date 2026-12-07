using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.LeaveBalances;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Enums;

namespace LeaveFlow.Application.Services;

public sealed class LeaveBalanceService : ILeaveBalanceService
{
    private readonly ICurrentEmployeeService _currentEmployeeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly ILeaveRequestRepository _leaveRequestRepository;

    public LeaveBalanceService(
        ICurrentEmployeeService currentEmployeeService,
        ICurrentUserService currentUserService,
        ILeaveTypeRepository leaveTypeRepository,
        ILeaveRequestRepository leaveRequestRepository
    )
    {
        _currentEmployeeService = currentEmployeeService;
        _currentUserService = currentUserService;
        _leaveTypeRepository = leaveTypeRepository;
        _leaveRequestRepository = leaveRequestRepository;
    }

    public async Task<Result<IReadOnlyList<LeaveBalanceResponse>>> GetMyBalancesAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<IReadOnlyList<LeaveBalanceResponse>>.Failure(employeeResult.Error);
        }

        if (!IsEmployeeOrManager())
        {
            return Result<IReadOnlyList<LeaveBalanceResponse>>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var employee = employeeResult.Value;
        var year = DateTime.UtcNow.Year;

        var leaveTypes = await _leaveTypeRepository.GetAllAsync(cancellationToken);
        var requests = await _leaveRequestRepository.GetByEmployeeIdAsync(
            employee.Id,
            cancellationToken
        );

        var balances = leaveTypes
            .Select(leaveType =>
            {
                // Pending and approved requests use up the balance. Rejected ones do not.
                var usedDays = requests
                    .Where(request =>
                        request.LeaveTypeId == leaveType.Id
                        && request.StartDate.Year == year
                        && request.Status != LeaveStatus.Rejected
                    )
                    .Sum(request => request.TotalDays);

                int? remainingDays = leaveType.AnnualEntitlement is int entitlement
                    ? Math.Max(0, entitlement - usedDays)
                    : null;

                return new LeaveBalanceResponse(
                    leaveType.Id,
                    leaveType.Name,
                    leaveType.AnnualEntitlement,
                    leaveType.MaxConsecutiveDays,
                    usedDays,
                    remainingDays
                );
            })
            .ToList();

        return Result<IReadOnlyList<LeaveBalanceResponse>>.Success(balances);
    }

    private bool IsEmployeeOrManager()
    {
        return _currentUserService.IsInRole(RoleConstants.Employee)
            || _currentUserService.IsInRole(RoleConstants.Manager);
    }
}
