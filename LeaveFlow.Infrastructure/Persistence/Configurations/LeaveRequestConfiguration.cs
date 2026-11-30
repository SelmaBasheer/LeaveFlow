using LeaveFlow.Domain.Constants;
using LeaveFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeaveFlow.Infrastructure.Persistence.Configurations;

public sealed class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.ToTable("LeaveRequests", table =>
        {
            table.HasCheckConstraint("CK_LeaveRequests_DateRange", "[EndDate] >= [StartDate]");

            table.HasCheckConstraint("CK_LeaveRequests_Status", "[Status] IN (1, 2, 3)");

            table.HasCheckConstraint(
                "CK_LeaveRequests_SelfReview",
                "[ReviewedById] IS NULL OR [ReviewedById] <> [EmployeeId]"
            );
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartDate).HasColumnType("date").IsRequired();

        builder.Property(x => x.EndDate).HasColumnType("date").IsRequired();

        builder
            .Property(x => x.Reason)
            .IsRequired()
            .HasMaxLength(DomainConstants.MaxLeaveReasonLength);

        builder.Property(x => x.Status).HasConversion<int>().IsRequired();

        builder.Property(x => x.AppliedAt).IsRequired();

        builder.Property(x => x.ReviewedAt).IsRequired(false);

        builder.Ignore(x => x.TotalDays);

        builder
            .HasOne(x => x.Employee)
            .WithMany(x => x.LeaveRequests)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.LeaveType)
            .WithMany(x => x.LeaveRequests)
            .HasForeignKey(x => x.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.ReviewedBy)
            .WithMany()
            .HasForeignKey(x => x.ReviewedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.EmployeeId,
            x.Status,
            x.StartDate,
            x.EndDate,
        });

        builder.Property<byte[]>("RowVersion").IsRowVersion();
    }
}
