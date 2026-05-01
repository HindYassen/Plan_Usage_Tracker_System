using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Customer_Plan_Task.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    MobileNumber = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Limit = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomerPlans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CustomerId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PlanId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UsedCount = table.Column<int>(type: "INTEGER", nullable: false),
                    GraceCount = table.Column<int>(type: "INTEGER", nullable: false),
                    GraceUsed = table.Column<int>(type: "INTEGER", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    ExpirationDate = table.Column<DateOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerPlans_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerPlans_Plans_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "MobileNumber", "Name" },
                values: new object[,]
                {
                    { new Guid("b2b2b2b2-0000-0000-0000-000000000001"), "ahmed@example.com", "1234567890", "Ahmed" },
                    { new Guid("b2b2b2b2-0000-0000-0000-000000000002"), "adel@example.com", "0987654321", "Adel" },
                    { new Guid("b2b2b2b2-0000-0000-0000-000000000003"), "Samer@example.com", "0987654321", "Samer" }
                });

            migrationBuilder.InsertData(
                table: "Plans",
                columns: new[] { "Id", "Limit", "Name" },
                values: new object[,]
                {
                    { new Guid("a1a1a1a1-0000-0000-0000-000000000001"), 50, "PlanA" },
                    { new Guid("a1a1a1a1-0000-0000-0000-000000000002"), 200, "PlanB" },
                    { new Guid("a1a1a1a1-0000-0000-0000-000000000003"), 1000, "PlanC" }
                });

            migrationBuilder.InsertData(
                table: "CustomerPlans",
                columns: new[] { "Id", "CustomerId", "ExpirationDate", "GraceCount", "GraceUsed", "PlanId", "StartDate", "UsedCount" },
                values: new object[,]
                {
                    { new Guid("c3c3c3c3-0000-0000-0000-000000000001"), new Guid("b2b2b2b2-0000-0000-0000-000000000001"), new DateOnly(2026, 4, 9), 10, 0, new Guid("a1a1a1a1-0000-0000-0000-000000000001"), new DateOnly(2026, 4, 1), 0 },
                    { new Guid("c3c3c3c3-0000-0000-0000-000000000002"), new Guid("b2b2b2b2-0000-0000-0000-000000000002"), new DateOnly(2026, 5, 1), 50, 0, new Guid("a1a1a1a1-0000-0000-0000-000000000002"), new DateOnly(2026, 4, 1), 0 },
                    { new Guid("c3c3c3c3-0000-0000-0000-000000000003"), new Guid("b2b2b2b2-0000-0000-0000-000000000003"), new DateOnly(2026, 5, 1), 50, 0, new Guid("a1a1a1a1-0000-0000-0000-000000000003"), new DateOnly(2026, 4, 1), 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPlans_CustomerId",
                table: "CustomerPlans",
                column: "CustomerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPlans_PlanId",
                table: "CustomerPlans",
                column: "PlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerPlans");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Plans");
        }
    }
}
