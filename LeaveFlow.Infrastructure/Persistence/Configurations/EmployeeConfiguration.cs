using LeaveFlow.Domain.Constants;
using LeaveFlow.Domain.Entities;
using LeaveFlow.Domain.Enums;
using LeaveFlow.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeaveFlow.Infrastructure.Persistence.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(x => x.Id);

        // Required: every employee has a login account, created together with the employee.
        builder
            .Property(x => x.IdentityUserId)
            .IsRequired()
            .HasMaxLength(DomainConstants.MaxIdentityUserIdLength);

        builder
            .Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(DomainConstants.MaxFirstNameLength);

        builder
            .Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(DomainConstants.MaxLastNameLength);

        builder.Property(x => x.Email).IsRequired().HasMaxLength(DomainConstants.MaxEmailLength);

        // Stored as text (Employee, Manager, Admin) so the database stays readable.
        builder
            .Property(x => x.Role)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(EmployeeRole.Employee);

        builder.Property(x => x.CreatedAt).IsRequired();

        // Each login belongs to at most one employee.
        builder.HasIndex(x => x.IdentityUserId).IsUnique();

        builder.HasIndex(x => x.Email).IsUnique();

        builder.HasIndex(x => x.ManagerId);

        // The login must exist for the employee to exist. Deleting a login that still has an
        // employee is blocked, so the two cannot drift apart.
        builder
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.IdentityUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Manager)
            .WithMany(x => x.TeamMembers)
            .HasForeignKey(x => x.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
