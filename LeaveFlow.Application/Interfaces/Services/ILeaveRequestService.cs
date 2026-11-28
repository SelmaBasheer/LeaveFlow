using LeaveFlow.Application.DTOs.LeaveRequests;
using LeaveFlow.Domain.Common;

namespace LeaveFlow.Application.Interfaces.Services;

public interface ILeaveRequestService
{
    Task<Result<LeaveRequestResponse>> ApplyAsync(
        CreateLeaveRequest request,
        CancellationToken cancellationToken = default
    );

    Task<Result<IReadOnlyList<LeaveRequestResponse>>> GetMyRequestsAsync(
        CancellationToken cancellationToken = default
    );

    Task<Result<IReadOnlyList<LeaveRequestResponse>>> GetTeamRequestsAsync(
        CancellationToken cancellationToken = default
    );

    Task<Result> ApproveAsync(int leaveRequestId, CancellationToken cancellationToken = default);

    Task<Result> RejectAsync(int leaveRequestId, CancellationToken cancellationToken = default);
}
