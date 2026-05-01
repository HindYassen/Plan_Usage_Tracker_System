using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Customer_Plan_Task.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "CustomerPlans",
                keyColumn: "Id",
                keyValue: new Guid("c3c3c3c3-0000-0000-0000-000000000001"),
                column: "ExpirationDate",
                value: new DateOnly(2026, 5, 1));

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-0000-0000-0000-000000000001"),
                columns: new[] { "Email", "MobileNumber" },
                values: new object[] { "ahmed@example.com", "1234567890" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-0000-0000-0000-000000000002"),
                columns: new[] { "Email", "MobileNumber" },
                values: new object[] { "adel@example.com", "0987654321" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                table: "Customers");

            migrationBuilder.UpdateData(
                table: "CustomerPlans",
                keyColumn: "Id",
                keyValue: new Guid("c3c3c3c3-0000-0000-0000-000000000001"),
                column: "ExpirationDate",
                value: new DateOnly(2026, 4, 29));
        }
    }
}
