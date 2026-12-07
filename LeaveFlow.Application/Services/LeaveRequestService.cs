using System.Data;
using LeaveFlow.Application.Constants;
using LeaveFlow.Application.DTOs.LeaveRequests;
using LeaveFlow.Application.Errors;
using LeaveFlow.Application.Interfaces.Repositories;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;
using LeaveFlow.Domain.Errors;

namespace LeaveFlow.Application.Services;

public sealed class LeaveRequestService : ILeaveRequestService
{
    private readonly ICurrentEmployeeService _currentEmployeeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LeaveRequestService(
        ICurrentEmployeeService currentEmployeeService,
        ICurrentUserService currentUserService,
        ILeaveRequestRepository leaveRequestRepository,
        ILeaveTypeRepository leaveTypeRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork
    )
    {
        _currentEmployeeService = currentEmployeeService;
        _currentUserService = currentUserService;
        _leaveRequestRepository = leaveRequestRepository;
        _leaveTypeRepository = leaveTypeRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LeaveRequestResponse>> ApplyAsync(
        CreateLeaveRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<LeaveRequestResponse>.Failure(employeeResult.Error);
        }

        if (!IsEmployeeOrManager())
        {
            return Result<LeaveRequestResponse>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var employee = employeeResult.Value;

        var leaveRequestResult = LeaveRequest.Create(
            employee.Id,
            request.LeaveTypeId,
            request.StartDate,
            request.EndDate,
            request.Reason
        );

        if (leaveRequestResult.IsFailure)
        {
            return Result<LeaveRequestResponse>.Failure(leaveRequestResult.Error);
        }

        var leaveType = await _leaveTypeRepository.GetByIdAsync(
            request.LeaveTypeId,
            cancellationToken
        );

        if (leaveType is null)
        {
            return Result<LeaveRequestResponse>.Failure(LeaveTypeErrors.NotFound);
        }

        await using var transaction = await _unitOfWork.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken
        );

        var hasOverlappingLeave = await _leaveRequestRepository.HasOverlappingLeaveAsync(
            employee.Id,
            request.StartDate,
            request.EndDate,
            cancellationToken
        );

        if (hasOverlappingLeave)
        {
            return Result<LeaveRequestResponse>.Failure(LeaveRequestErrors.OverlappingLeave);
        }

        var limitResult = await CheckLeaveLimitsAsync(
            employee.Id,
            leaveType,
            leaveRequestResult.Value,
            cancellationToken
        );

        if (limitResult.IsFailure)
        {
            return Result<LeaveRequestResponse>.Failure(limitResult.Error);
        }

        var leaveRequest = leaveRequestResult.Value;

        await _leaveRequestRepository.AddAsync(leaveRequest, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        var response = new LeaveRequestResponse(
            leaveRequest.Id,
            employee.Id,
            $"{employee.FirstName} {employee.LastName}",
            leaveType.Id,
            leaveType.Name,
            leaveRequest.StartDate,
            leaveRequest.EndDate,
            leaveRequest.TotalDays,
            leaveRequest.Reason,
            leaveRequest.Status,
            leaveRequest.AppliedAt,
            null,
            null,
            null
        );

        return Result<LeaveRequestResponse>.Success(response);
    }

    public async Task<Result<IReadOnlyList<LeaveRequestResponse>>> GetMyRequestsAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<IReadOnlyList<LeaveRequestResponse>>.Failure(employeeResult.Error);
        }

        if (!IsEmployeeOrManager())
        {
            return Result<IReadOnlyList<LeaveRequestResponse>>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var employee = employeeResult.Value;

        var leaveRequests = await _leaveRequestRepository.GetByEmployeeIdAsync(
            employee.Id,
            cancellationToken
        );

        var response = leaveRequests.Select(MapToResponse).ToList();

        return Result<IReadOnlyList<LeaveRequestResponse>>.Success(response);
    }

    // A manager sees requests from their direct reports. An admin also sees requests from
    // managers who report to nobody, because the admin approves those.
    public async Task<Result<IReadOnlyList<LeaveRequestResponse>>> GetTeamRequestsAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result<IReadOnlyList<LeaveRequestResponse>>.Failure(employeeResult.Error);
        }

        if (!IsManagerOrAdmin())
        {
            return Result<IReadOnlyList<LeaveRequestResponse>>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var reviewer = employeeResult.Value;

        var leaveRequests = (
            await _leaveRequestRepository.GetByManagerIdAsync(reviewer.Id, cancellationToken)
        ).ToList();

        if (_currentUserService.IsInRole(RoleConstants.Admin))
        {
            leaveRequests.AddRange(await GetTopManagerRequestsAsync(cancellationToken));
        }

        var response = leaveRequests.Select(MapToResponse).ToList();

        return Result<IReadOnlyList<LeaveRequestResponse>>.Success(response);
    }

    public Task<Result> ApproveAsync(
        int leaveRequestId,
        CancellationToken cancellationToken = default
    )
    {
        return ReviewAsync(leaveRequestId, LeaveStatus.Approved, cancellationToken);
    }

    public Task<Result> RejectAsync(
        int leaveRequestId,
        CancellationToken cancellationToken = default
    )
    {
        return ReviewAsync(leaveRequestId, LeaveStatus.Rejected, cancellationToken);
    }

    // Checks the per-stretch maximum first, then the yearly entitlement.
    // Rejected requests do not count, so a person can apply again after a rejection.
    private async Task<Result> CheckLeaveLimitsAsync(
        int employeeId,
        LeaveType leaveType,
        LeaveRequest leaveRequest,
        CancellationToken cancellationToken
    )
    {
        if (leaveType.MaxConsecutiveDays is int maxDays && leaveRequest.TotalDays > maxDays)
        {
            return Result.Failure(LeaveLimitErrors.TooManyConsecutiveDays(maxDays));
        }

        if (leaveType.AnnualEntitlement is not int entitlement)
        {
            return Result.Success();
        }

        var existing = await _leaveRequestRepository.GetByEmployeeIdAsync(
            employeeId,
            cancellationToken
        );

        var usedThisYear = existing
            .Where(request =>
                request.LeaveTypeId == leaveType.Id
                && request.StartDate.Year == leaveRequest.StartDate.Year
                && request.Status != LeaveStatus.Rejected
            )
            .Sum(request => request.TotalDays);

        var remainingDays = Math.Max(0, entitlement - usedThisYear);

        if (leaveRequest.TotalDays > remainingDays)
        {
            return Result.Failure(LeaveLimitErrors.ExceedsAnnualEntitlement(remainingDays));
        }

        return Result.Success();
    }

    private async Task<Result> ReviewAsync(
        int leaveRequestId,
        LeaveStatus status,
        CancellationToken cancellationToken
    )
    {
        var employeeResult = await _currentEmployeeService.GetCurrentEmployeeAsync(
            cancellationToken
        );

        if (employeeResult.IsFailure)
        {
            return Result.Failure(employeeResult.Error);
        }

        if (!IsManagerOrAdmin())
        {
            return Result.Failure(AuthenticationErrors.InsufficientPermissions);
        }

        var reviewer = employeeResult.Value;

        var leaveRequest = await _leaveRequestRepository.GetByIdAsync(
            leaveRequestId,
            cancellationToken
        );

        if (leaveRequest is null)
        {
            return Result.Failure(LeaveRequestErrors.NotFound);
        }

        if (leaveRequest.EmployeeId == reviewer.Id)
        {
            return Result.Failure(LeaveRequestErrors.SelfApproval);
        }

        var employee = await _employeeRepository.GetByIdAsync(
            leaveRequest.EmployeeId,
            cancellationToken
        );

        if (employee is null)
        {
            return Result.Failure(EmployeeErrors.NotFound);
        }

        if (!CanReview(reviewer, employee))
        {
            return Result.Failure(LeaveRequestErrors.UnauthorizedReviewer);
        }

        var reviewResult = status switch
        {
            LeaveStatus.Approved => leaveRequest.Approve(reviewer.Id),
            LeaveStatus.Rejected => leaveRequest.Reject(reviewer.Id),
            _ => throw new ArgumentOutOfRangeException(nameof(status)),
        };

        if (reviewResult.IsFailure)
        {
            return reviewResult;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    // A manager reviews their direct reports. An admin reviews managers who report to nobody.
    private bool CanReview(Employee reviewer, Employee employee)
    {
        if (employee.ManagerId == reviewer.Id)
        {
            return true;
        }

        return _currentUserService.IsInRole(RoleConstants.Admin)
            && employee.ManagerId is null
            && employee.Role == EmployeeRole.Manager;
    }

    // Requests from managers who report to nobody, for the admin to approve.
    private async Task<List<LeaveRequest>> GetTopManagerRequestsAsync(
        CancellationToken cancellationToken
    )
    {
        var employees = await _employeeRepository.GetAllAsync(cancellationToken);

        var topManagers = employees.Where(employee =>
            employee.ManagerId is null && employee.Role == EmployeeRole.Manager
        );

        var requests = new List<LeaveRequest>();

        foreach (var manager in topManagers)
        {
            requests.AddRange(
                await _leaveRequestRepository.GetByEmployeeIdAsync(manager.Id, cancellationToken)
            );
        }

        return requests;
    }

    private bool IsEmployeeOrManager()
    {
        return _currentUserService.IsInRole(RoleConstants.Employee)
            || _currentUserService.IsInRole(RoleConstants.Manager);
    }

    private bool IsManagerOrAdmin()
    {
        return _currentUserService.IsInRole(RoleConstants.Manager)
            || _currentUserService.IsInRole(RoleConstants.Admin);
    }

    private static LeaveRequestResponse MapToResponse(LeaveRequest leaveRequest)
    {
        return new LeaveRequestResponse(
            leaveRequest.Id,
            leaveRequest.EmployeeId,
            $"{leaveRequest.Employee.FirstName} {leaveRequest.Employee.LastName}",
            leaveRequest.LeaveTypeId,
            leaveRequest.LeaveType.Name,
            leaveRequest.StartDate,
            leaveRequest.EndDate,
            leaveRequest.TotalDays,
            leaveRequest.Reason,
            leaveRequest.Status,
            leaveRequest.AppliedAt,
            leaveRequest.ReviewedById,
            leaveRequest.ReviewedBy is null
                ? null
                : $"{leaveRequest.ReviewedBy.FirstName} {leaveRequest.ReviewedBy.LastName}",
            leaveRequest.ReviewedAt
        );
    }
}
