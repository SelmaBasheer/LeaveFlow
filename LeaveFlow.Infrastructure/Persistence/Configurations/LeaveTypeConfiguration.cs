using LeaveFlow.Domain.Constants;
using LeaveFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeaveFlow.Infrastructure.Persistence.Configurations;

public sealed class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
{
    public void Configure(EntityTypeBuilder<LeaveType> builder)
    {
        builder.ToTable("LeaveTypes");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(DomainConstants.MaxLeaveTypeNameLength);

        builder
            .Property(x => x.Description)
            .HasMaxLength(DomainConstants.MaxLeaveTypeDescriptionLength)
            .IsRequired(false);

        builder.HasIndex(x => x.Name).IsUnique();
    }
}
