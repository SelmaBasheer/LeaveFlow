using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Constants;
using LeaveFlow.Domain.Errors;

namespace LeaveFlow.Domain.Entities;

public class LeaveType
{
    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    // Null means no limit.
    public int? MaxConsecutiveDays { get; private set; }

    // Days an employee may take of this type in one calendar year. Null means no limit.
    public int? AnnualEntitlement { get; private set; }

    public ICollection<LeaveRequest> LeaveRequests { get; private set; } = new List<LeaveRequest>();

    private LeaveType() { }

    private LeaveType(
        string name,
        string? description,
        int? maxConsecutiveDays,
        int? annualEntitlement
    )
    {
        Name = name;
        Description = description;
        MaxConsecutiveDays = maxConsecutiveDays;
        AnnualEntitlement = annualEntitlement;
    }

    public static Result<LeaveType> Create(
        string name,
        string? description = null,
        int? maxConsecutiveDays = null,
        int? annualEntitlement = null
    )
    {
        var validation = Validate(name, description, maxConsecutiveDays, annualEntitlement);

        if (validation.IsFailure)
        {
            return Result<LeaveType>.Failure(validation.Error);
        }

        var leaveType = new LeaveType(
            name.Trim(),
            NormalizeDescription(description),
            maxConsecutiveDays,
            annualEntitlement
        );

        return Result<LeaveType>.Success(leaveType);
    }

    public Result Update(
        string name,
        string? description,
        int? maxConsecutiveDays,
        int? annualEntitlement
    )
    {
        var validation = Validate(name, description, maxConsecutiveDays, annualEntitlement);

        if (validation.IsFailure)
        {
            return validation;
        }

        Name = name.Trim();
        Description = NormalizeDescription(description);
        MaxConsecutiveDays = maxConsecutiveDays;
        AnnualEntitlement = annualEntitlement;

        return Result.Success();
    }

    private static Result Validate(
        string name,
        string? description,
        int? maxConsecutiveDays,
        int? annualEntitlement
    )
    {
        if (
            string.IsNullOrWhiteSpace(name)
            || name.Trim().Length > DomainConstants.MaxLeaveTypeNameLength
        )
        {
            return Result.Failure(LeaveTypeErrors.InvalidName);
        }

        if (
            description is not null
            && description.Trim().Length > DomainConstants.MaxLeaveTypeDescriptionLength
        )
        {
            return Result.Failure(LeaveTypeErrors.InvalidDescription);
        }

        if (maxConsecutiveDays is <= 0 || annualEntitlement is < 0)
        {
            return Result.Failure(LeaveTypeLimitErrors.InvalidLimit);
        }

        return Result.Success();
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
