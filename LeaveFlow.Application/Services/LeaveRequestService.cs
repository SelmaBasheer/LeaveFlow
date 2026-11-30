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

        if (!_currentUserService.IsInRole(RoleConstants.Employee))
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

        if (!_currentUserService.IsInRole(RoleConstants.Employee))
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

        if (!_currentUserService.IsInRole(RoleConstants.Manager))
        {
            return Result<IReadOnlyList<LeaveRequestResponse>>.Failure(
                AuthenticationErrors.InsufficientPermissions
            );
        }

        var manager = employeeResult.Value;

        var leaveRequests = await _leaveRequestRepository.GetByManagerIdAsync(
            manager.Id,
            cancellationToken
        );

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

        if (!_currentUserService.IsInRole(RoleConstants.Manager))
        {
            return Result.Failure(AuthenticationErrors.InsufficientPermissions);
        }

        var manager = employeeResult.Value;

        var leaveRequest = await _leaveRequestRepository.GetByIdAsync(
            leaveRequestId,
            cancellationToken
        );

        if (leaveRequest is null)
        {
            return Result.Failure(LeaveRequestErrors.NotFound);
        }

        if (leaveRequest.EmployeeId == manager.Id)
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

        if (employee.ManagerId != manager.Id)
        {
            return Result.Failure(LeaveRequestErrors.UnauthorizedReviewer);
        }

        var reviewResult = status switch
        {
            LeaveStatus.Approved => leaveRequest.Approve(manager.Id),
            LeaveStatus.Rejected => leaveRequest.Reject(manager.Id),
            _ => throw new ArgumentOutOfRangeException(nameof(status)),
        };

        if (reviewResult.IsFailure)
        {
            return reviewResult;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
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
