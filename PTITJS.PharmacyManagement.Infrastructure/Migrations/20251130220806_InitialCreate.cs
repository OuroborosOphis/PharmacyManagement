using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PTITJS.PharmacyManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Medicines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated."),
                    CreatedById = table.Column<int>(type: "int", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<int>(type: "int", nullable: true, comment: "The ID of the user who last updated the entity.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated."),
                    CreatedById = table.Column<int>(type: "int", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<int>(type: "int", nullable: true, comment: "The ID of the user who last updated the entity.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Medicines_CreatedById",
                table: "Medicines",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Medicines_UpdatedById",
                table: "Medicines",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreatedById",
                table: "Users",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UpdatedById",
                table: "Users",
                column: "UpdatedById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Medicines");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
