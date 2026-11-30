using System.Net.Mail;
using LeaveFlow.Domain.Common;
using LeaveFlow.Domain.Constants;
using LeaveFlow.Domain.Errors;

namespace LeaveFlow.Domain.Entities;

public class Employee
{
    public int Id { get; private set; }

    public string KeycloakUserId { get; private set; } = string.Empty;

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public int? ManagerId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    // Navigation properties
    // Self-referencing relationship
    // An employee's manager is also an employee
    public Employee? Manager { get; private set; }

    public ICollection<Employee> TeamMembers { get; private set; } = new List<Employee>();

    public ICollection<LeaveRequest> LeaveRequests { get; private set; } = new List<LeaveRequest>();

    // Required for EF Core
    private Employee() { }

    private Employee(
        string keycloakUserId,
        string firstName,
        string lastName,
        string email,
        int? managerId
    )
    {
        KeycloakUserId = keycloakUserId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        ManagerId = managerId;
        CreatedAt = DateTime.UtcNow;
    }

    public static Result<Employee> Create(
        string keycloakUserId,
        string firstName,
        string lastName,
        string email,
        int? managerId = null
    )
    {
        if (
            string.IsNullOrWhiteSpace(keycloakUserId)
            || keycloakUserId.Length > DomainConstants.MaxKeycloakUserIdLength
        )
        {
            return Result<Employee>.Failure(EmployeeErrors.InvalidKeycloakUserId);
        }

        if (
            string.IsNullOrWhiteSpace(firstName)
            || firstName.Trim().Length > DomainConstants.MaxFirstNameLength
        )
        {
            return Result<Employee>.Failure(EmployeeErrors.InvalidFirstName);
        }

        if (
            string.IsNullOrWhiteSpace(lastName)
            || lastName.Trim().Length > DomainConstants.MaxLastNameLength
        )
        {
            return Result<Employee>.Failure(EmployeeErrors.InvalidLastName);
        }

        if (
            string.IsNullOrWhiteSpace(email)
            || email.Trim().Length > DomainConstants.MaxEmailLength
            || !MailAddress.TryCreate(email.Trim(), out var address)
            || address.Address != email.Trim()
        )
        {
            return Result<Employee>.Failure(EmployeeErrors.InvalidEmail);
        }

        var employee = new Employee(
            keycloakUserId,
            firstName.Trim(),
            lastName.Trim(),
            email.Trim(),
            managerId
        );

        return Result<Employee>.Success(employee);
    }
}
