using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EMS.API.Migrations
{
    /// <inheritdoc />
    public partial class Initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "Department", "Email", "FirstName", "JobTitle", "JoinDate", "LastName", "Salary", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 2, 9, 0, 0, 0, DateTimeKind.Utc), "Engineering", "aarav.sharma@xyz.com", "Aarav", "Software Engineer", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Sharma", 820000m, "Active" },
                    { 2, new DateTime(2026, 1, 3, 9, 0, 0, 0, DateTimeKind.Utc), "Engineering", "priya.nair@xyz.com", "Priya", "QA Engineer", new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Nair", 640000m, "Active" },
                    { 3, new DateTime(2026, 1, 4, 9, 0, 0, 0, DateTimeKind.Utc), "HR", "rahul.verma@xyz.com", "Rahul", "HR Manager", new DateTime(2024, 1, 21, 0, 0, 0, 0, DateTimeKind.Utc), "Verma", 710000m, "Active" },
                    { 4, new DateTime(2026, 1, 5, 9, 0, 0, 0, DateTimeKind.Utc), "Finance", "sneha.iyer@xyz.com", "Sneha", "Financial Analyst", new DateTime(2024, 1, 23, 0, 0, 0, 0, DateTimeKind.Utc), "Iyer", 690000m, "Inactive" },
                    { 5, new DateTime(2026, 1, 6, 9, 0, 0, 0, DateTimeKind.Utc), "Engineering", "vikram.singh@xyz.com", "Vikram", "Tech Lead", new DateTime(2024, 1, 24, 0, 0, 0, 0, DateTimeKind.Utc), "Singh", 1180000m, "Active" },
                    { 6, new DateTime(2026, 1, 7, 9, 0, 0, 0, DateTimeKind.Utc), "Marketing", "neha.kapoor@xyz.com", "Neha", "Marketing Executive", new DateTime(2024, 1, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Kapoor", 560000m, "Active" },
                    { 7, new DateTime(2026, 1, 8, 9, 0, 0, 0, DateTimeKind.Utc), "Sales", "arjun.das@xyz.com", "Arjun", "Sales Associate", new DateTime(2024, 1, 29, 0, 0, 0, 0, DateTimeKind.Utc), "Das", 590000m, "Active" },
                    { 8, new DateTime(2026, 1, 9, 9, 0, 0, 0, DateTimeKind.Utc), "Support", "meera.joshi@xyz.com", "Meera", "Support Engineer", new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Joshi", 520000m, "Inactive" },
                    { 9, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Utc), "Finance", "karan.malhotra@xyz.com", "Karan", "Accountant", new DateTime(2024, 2, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Malhotra", 610000m, "Active" },
                    { 10, new DateTime(2026, 1, 11, 9, 0, 0, 0, DateTimeKind.Utc), "Engineering", "ananya.rao@xyz.com", "Ananya", "Product Designer", new DateTime(2024, 2, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Rao", 780000m, "Active" },
                    { 11, new DateTime(2026, 1, 12, 9, 0, 0, 0, DateTimeKind.Utc), "Operations", "dev.patel@xyz.com", "Dev", "Operations Analyst", new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Patel", 650000m, "Active" },
                    { 12, new DateTime(2026, 1, 13, 9, 0, 0, 0, DateTimeKind.Utc), "Marketing", "ishita.sen@xyz.com", "Ishita", "Content Strategist", new DateTime(2024, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Sen", 600000m, "Active" },
                    { 13, new DateTime(2026, 1, 14, 9, 0, 0, 0, DateTimeKind.Utc), "Support", "rohan.bose@xyz.com", "Rohan", "Customer Success Manager", new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Bose", 730000m, "Inactive" },
                    { 14, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Utc), "HR", "pooja.kulkarni@xyz.com", "Pooja", "Talent Acquisition Specialist", new DateTime(2024, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Kulkarni", 620000m, "Active" },
                    { 15, new DateTime(2026, 1, 16, 9, 0, 0, 0, DateTimeKind.Utc), "Sales", "manish.gupta@xyz.com", "Manish", "Regional Sales Manager", new DateTime(2024, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), "Gupta", 940000m, "Active" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Utc), "$2a$12$DRgZwDs2NFldoEVuUV7g3O0KYli5fgF61cR2ACfAi6/Lbsydnc4vO", "Admin", "admin" },
                    { 2, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Utc), "$2a$12$akRaFitXJ2EaxGSjz.a6keeIqrNGjFhdb91Q42tCKpSZQdXVMCpni", "Viewer", "viewer" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
