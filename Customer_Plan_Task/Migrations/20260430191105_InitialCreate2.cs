using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Customer_Plan_Task.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CustomerPlans",
                columns: new[] { "Id", "CustomerId", "ExpirationDate", "GraceCount", "GraceUsed", "PlanId", "StartDate", "TotalCount", "UsedCount" },
                values: new object[] { new Guid("c3c3c3c3-0000-0000-0000-000000000002"), new Guid("b2b2b2b2-0000-0000-0000-000000000002"), new DateOnly(2026, 5, 1), 5, 0, new Guid("a1a1a1a1-0000-0000-0000-000000000002"), new DateOnly(2026, 4, 1), 50, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CustomerPlans",
                keyColumn: "Id",
                keyValue: new Guid("c3c3c3c3-0000-0000-0000-000000000002"));
        }
    }
}
