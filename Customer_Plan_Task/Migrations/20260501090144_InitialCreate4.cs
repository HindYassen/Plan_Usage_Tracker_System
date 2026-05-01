using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Customer_Plan_Task.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CustomerPlans_CustomerId",
                table: "CustomerPlans");

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "MobileNumber", "Name" },
                values: new object[] { new Guid("b2b2b2b2-0000-0000-0000-000000000003"), "Samer@example.com", "0987654321", "Samer" });

            migrationBuilder.InsertData(
                table: "CustomerPlans",
                columns: new[] { "Id", "CustomerId", "ExpirationDate", "GraceCount", "GraceUsed", "PlanId", "StartDate", "UsedCount" },
                values: new object[] { new Guid("c3c3c3c3-0000-0000-0000-000000000003"), new Guid("b2b2b2b2-0000-0000-0000-000000000003"), new DateOnly(2026, 5, 1), 5, 0, new Guid("a1a1a1a1-0000-0000-0000-000000000003"), new DateOnly(2026, 4, 1), 0 });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPlans_CustomerId",
                table: "CustomerPlans",
                column: "CustomerId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CustomerPlans_CustomerId",
                table: "CustomerPlans");

            migrationBuilder.DeleteData(
                table: "CustomerPlans",
                keyColumn: "Id",
                keyValue: new Guid("c3c3c3c3-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-0000-0000-0000-000000000003"));

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPlans_CustomerId",
                table: "CustomerPlans",
                column: "CustomerId");
        }
    }
}
