using LeaveFlow.Domain.Constants;
using LeaveFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeaveFlow.Infrastructure.Persistence.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.KeycloakUserId)
            .IsRequired()
            .HasMaxLength(DomainConstants.MaxKeycloakUserIdLength);

        builder
            .Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(DomainConstants.MaxFirstNameLength);

        builder
            .Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(DomainConstants.MaxLastNameLength);

        builder.Property(x => x.Email).IsRequired().HasMaxLength(DomainConstants.MaxEmailLength);

        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.KeycloakUserId).IsUnique();

        builder.HasIndex(x => x.Email).IsUnique();

        builder.HasIndex(x => x.ManagerId);

        builder
            .HasOne(x => x.Manager)
            .WithMany(x => x.TeamMembers)
            .HasForeignKey(x => x.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
