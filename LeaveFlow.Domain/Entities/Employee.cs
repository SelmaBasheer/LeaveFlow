using System.Net.Mail;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Constants;
using LeaveFlow.Domain.Enums;
using LeaveFlow.Domain.Errors;

namespace LeaveFlow.Domain.Entities;

public class Employee
{
    public int Id { get; private set; }

    // The ASP.NET Core Identity user that holds this person's sign-in credentials.
    // Set when the employee is created, so every employee can sign in.
    public string IdentityUserId { get; private set; } = string.Empty;

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    // Source of truth for what the person can do. The login token is built from this value.
    public EmployeeRole Role { get; private set; } = EmployeeRole.Employee;

    // Optional: an employee does not have to report to anyone.
    public int? ManagerId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    // Navigation properties
    // Self-referencing relationship: an employee's manager is also an employee.
    public Employee? Manager { get; private set; }

    public ICollection<Employee> TeamMembers { get; private set; } = new List<Employee>();

    public ICollection<LeaveRequest> LeaveRequests { get; private set; } = new List<LeaveRequest>();

    // Required for EF Core
    private Employee() { }

    private Employee(
        string firstName,
        string lastName,
        string email,
        EmployeeRole role,
        string identityUserId,
        int? managerId
    )
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Role = role;
        IdentityUserId = identityUserId;
        ManagerId = managerId;
        CreatedAt = DateTime.UtcNow;
    }

    public static Result<Employee> Register(
        string firstName,
        string lastName,
        string email,
        EmployeeRole role,
        string identityUserId,
        int? managerId = null
    )
    {
        var validation = ValidateDetails(firstName, lastName, email);

        if (validation.IsFailure)
        {
            return Result<Employee>.Failure(validation.Error);
        }

        if (!Enum.IsDefined(role))
        {
            return Result<Employee>.Failure(EmployeeErrors.InvalidRole);
        }

        if (
            string.IsNullOrWhiteSpace(identityUserId)
            || identityUserId.Length > DomainConstants.MaxIdentityUserIdLength
        )
        {
            return Result<Employee>.Failure(EmployeeErrors.InvalidIdentityUserId);
        }

        if (managerId is <= 0)
        {
            return Result<Employee>.Failure(EmployeeErrors.InvalidManager);
        }

        var employee = new Employee(
            firstName.Trim(),
            lastName.Trim(),
            email.Trim(),
            role,
            identityUserId,
            managerId
        );

        return Result<Employee>.Success(employee);
    }

    public Result ChangeRole(EmployeeRole role)
    {
        if (!Enum.IsDefined(role))
        {
            return Result.Failure(EmployeeErrors.InvalidRole);
        }

        Role = role;

        return Result.Success();
    }

    public Result UpdateDetails(string firstName, string lastName, string email)
    {
        var validation = ValidateDetails(firstName, lastName, email);

        if (validation.IsFailure)
        {
            return validation;
        }

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim();

        return Result.Success();
    }

    // Existence and reporting-loop checks need the database, so the service performs them first.
    public Result AssignManager(int? managerId)
    {
        if (managerId is not null && managerId == Id)
        {
            return Result.Failure(EmployeeErrors.SelfManager);
        }

        ManagerId = managerId;

        return Result.Success();
    }

    private static Result ValidateDetails(string firstName, string lastName, string email)
    {
        if (
            string.IsNullOrWhiteSpace(firstName)
            || firstName.Trim().Length > DomainConstants.MaxFirstNameLength
        )
        {
            return Result.Failure(EmployeeErrors.InvalidFirstName);
        }

        if (
            string.IsNullOrWhiteSpace(lastName)
            || lastName.Trim().Length > DomainConstants.MaxLastNameLength
        )
        {
            return Result.Failure(EmployeeErrors.InvalidLastName);
        }

        if (
            string.IsNullOrWhiteSpace(email)
            || email.Trim().Length > DomainConstants.MaxEmailLength
            || !MailAddress.TryCreate(email.Trim(), out var address)
            || address.Address != email.Trim()
        )
        {
            return Result.Failure(EmployeeErrors.InvalidEmail);
        }

        return Result.Success();
    }
}
