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
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who last updated the entity."),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NationalDrugs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DrugName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DosageForm = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ActiveIngredients = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Manufacturer = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PackagingStandard = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DeclaredPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who last updated the entity."),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NationalDrugs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Medicines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NationalDrugId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MinStockLevel = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TotalStockQuantity = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who last updated the entity."),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Medicines_NationalDrugs_NationalDrugId",
                        column: x => x.NationalDrugId,
                        principalTable: "NationalDrugs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReputationScore = table.Column<int>(type: "int", nullable: true, defaultValue: 100),
                    PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who last updated the entity."),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicineCategories",
                columns: table => new
                {
                    MedicineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who last updated the entity.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicineCategories", x => new { x.MedicineId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_MedicineCategories_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedicineCategories_Medicines_MedicineId",
                        column: x => x.MedicineId,
                        principalTable: "Medicines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Batches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InboundDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CurrentQuantity = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who last updated the entity."),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Batches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Batches_Medicines_MedicineId",
                        column: x => x.MedicineId,
                        principalTable: "Medicines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuotationDeadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MedicineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentStock = table.Column<int>(type: "int", nullable: false),
                    RequestedQuantity = table.Column<int>(type: "int", nullable: false),
                    InternalNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuotationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SupplierNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who last updated the entity."),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseRequests_Medicines_MedicineId",
                        column: x => x.MedicineId,
                        principalTable: "Medicines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequests_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequests_Users_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierQuotations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfferedPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AiTotalScore = table.Column<float>(type: "real", nullable: true),
                    Evidence = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Sdk = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RejectReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who created the entity."),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The ID of the user who last updated the entity."),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "The date and time when the entity was created."),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "The date and time when the entity was last updated.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierQuotations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierQuotations_PurchaseRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "PurchaseRequests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupplierQuotations_Users_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Batches_CreatedById",
                table: "Batches",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Batches_MedicineId",
                table: "Batches",
                column: "MedicineId");

            migrationBuilder.CreateIndex(
                name: "IX_Batches_PurchaseRequestId",
                table: "Batches",
                column: "PurchaseRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Batches_UpdatedById",
                table: "Batches",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Code",
                table: "Categories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CreatedById",
                table: "Categories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_UpdatedById",
                table: "Categories",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MedicineCategories_CategoryId",
                table: "MedicineCategories",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicineCategories_CreatedById",
                table: "MedicineCategories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MedicineCategories_MedicineId_IsPrimary",
                table: "MedicineCategories",
                columns: new[] { "MedicineId", "IsPrimary" },
                unique: true,
                filter: "[IsPrimary] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_MedicineCategories_UpdatedById",
                table: "MedicineCategories",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Medicines_CreatedById",
                table: "Medicines",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Medicines_NationalDrugId",
                table: "Medicines",
                column: "NationalDrugId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Medicines_UpdatedById",
                table: "Medicines",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_NationalDrugs_CreatedById",
                table: "NationalDrugs",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_NationalDrugs_RegistrationNumber",
                table: "NationalDrugs",
                column: "RegistrationNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NationalDrugs_UpdatedById",
                table: "NationalDrugs",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_CreatedById",
                table: "PurchaseRequests",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_CreatedByUserId",
                table: "PurchaseRequests",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_MedicineId",
                table: "PurchaseRequests",
                column: "MedicineId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_QuotationId",
                table: "PurchaseRequests",
                column: "QuotationId",
                unique: true,
                filter: "[QuotationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_SupplierId",
                table: "PurchaseRequests",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_UpdatedById",
                table: "PurchaseRequests",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierQuotations_CreatedById",
                table: "SupplierQuotations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierQuotations_RequestId_SupplierId",
                table: "SupplierQuotations",
                columns: new[] { "RequestId", "SupplierId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierQuotations_SupplierId",
                table: "SupplierQuotations",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierQuotations_UpdatedById",
                table: "SupplierQuotations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreatedById",
                table: "Users",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UpdatedById",
                table: "Users",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Batches_PurchaseRequests_PurchaseRequestId",
                table: "Batches",
                column: "PurchaseRequestId",
                principalTable: "PurchaseRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseRequests_SupplierQuotations_QuotationId",
                table: "PurchaseRequests",
                column: "QuotationId",
                principalTable: "SupplierQuotations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRequests_Medicines_MedicineId",
                table: "PurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplierQuotations_PurchaseRequests_RequestId",
                table: "SupplierQuotations");

            migrationBuilder.DropTable(
                name: "Batches");

            migrationBuilder.DropTable(
                name: "MedicineCategories");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Medicines");

            migrationBuilder.DropTable(
                name: "NationalDrugs");

            migrationBuilder.DropTable(
                name: "PurchaseRequests");

            migrationBuilder.DropTable(
                name: "SupplierQuotations");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
