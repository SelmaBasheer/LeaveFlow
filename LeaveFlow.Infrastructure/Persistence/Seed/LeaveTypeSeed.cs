using LeaveFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Infrastructure.Persistence.Seed;

internal static class LeaveTypeSeed
{
    internal static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<LeaveType>()
            .HasData(
                new
                {
                    Id = 1,
                    Name = "Annual Leave",
                    Description = "Planned vacation or annual leave.",
                },
                new
                {
                    Id = 2,
                    Name = "Sick Leave",
                    Description = "Leave for illness or medical reasons.",
                },
                new
                {
                    Id = 3,
                    Name = "Casual Leave",
                    Description = "Leave for personal reasons.",
                },
                new
                {
                    Id = 4,
                    Name = "Unpaid Leave",
                    Description = "Leave without salary.",
                }
            );
    }
}
