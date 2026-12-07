using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LeaveTypeLimits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnnualEntitlement",
                table: "LeaveTypes",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "MaxConsecutiveDays",
                table: "LeaveTypes",
                type: "int",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AnnualEntitlement", "MaxConsecutiveDays" },
                values: new object[] { null, null }
            );

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AnnualEntitlement", "MaxConsecutiveDays" },
                values: new object[] { null, null }
            );

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AnnualEntitlement", "MaxConsecutiveDays" },
                values: new object[] { null, null }
            );

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AnnualEntitlement", "MaxConsecutiveDays" },
                values: new object[] { null, null }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "AnnualEntitlement", table: "LeaveTypes");

            migrationBuilder.DropColumn(name: "MaxConsecutiveDays", table: "LeaveTypes");
        }
    }
}
