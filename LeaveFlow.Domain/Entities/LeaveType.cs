using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Constants;
using LeaveFlow.Domain.Errors;

namespace LeaveFlow.Domain.Entities;

public class LeaveType
{
    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public ICollection<LeaveRequest> LeaveRequests { get; private set; } = new List<LeaveRequest>();

    private LeaveType() { }

    private LeaveType(string name, string? description)
    {
        Name = name;
        Description = description;
    }

    public static Result<LeaveType> Create(string name, string? description = null)
    {
        if (
            string.IsNullOrWhiteSpace(name)
            || name.Trim().Length > DomainConstants.MaxLeaveTypeNameLength
        )
        {
            return Result<LeaveType>.Failure(LeaveTypeErrors.InvalidName);
        }

        if (
            description is not null
            && description.Trim().Length > DomainConstants.MaxLeaveTypeDescriptionLength
        )
        {
            return Result<LeaveType>.Failure(LeaveTypeErrors.InvalidDescription);
        }

        var leaveType = new LeaveType(
            name.Trim(),
            string.IsNullOrWhiteSpace(description) ? null : description.Trim()
        );

        return Result<LeaveType>.Success(leaveType);
    }
}
