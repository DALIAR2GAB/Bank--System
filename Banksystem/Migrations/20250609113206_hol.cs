using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Banksystem.Migrations
{
    /// <inheritdoc />
    public partial class hol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "branchs",
                columns: table => new
                {
                    branchId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    branchName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    branchLocation = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_branchs", x => x.branchId);
                });

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    customerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    customerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    customerEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    customerPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.customerId);
                });

            migrationBuilder.CreateTable(
                name: "accounts",
                columns: table => new
                {
                    accountId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    accountNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    balance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    customerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accounts", x => x.accountId);
                    table.ForeignKey(
                        name: "FK_accounts_customers_customerId",
                        column: x => x.customerId,
                        principalTable: "customers",
                        principalColumn: "customerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bankcards",
                columns: table => new
                {
                    bankcardId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bankcardCardNumber = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    bankcardExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    customerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bankcards", x => x.bankcardId);
                    table.ForeignKey(
                        name: "FK_bankcards_customers_customerId",
                        column: x => x.customerId,
                        principalTable: "customers",
                        principalColumn: "customerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "branchcustomer",
                columns: table => new
                {
                    branchsbranchId = table.Column<int>(type: "int", nullable: false),
                    customerscustomerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_branchcustomer", x => new { x.branchsbranchId, x.customerscustomerId });
                    table.ForeignKey(
                        name: "FK_branchcustomer_branchs_branchsbranchId",
                        column: x => x.branchsbranchId,
                        principalTable: "branchs",
                        principalColumn: "branchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_branchcustomer_customers_customerscustomerId",
                        column: x => x.customerscustomerId,
                        principalTable: "customers",
                        principalColumn: "customerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_accounts_customerId",
                table: "accounts",
                column: "customerId");

            migrationBuilder.CreateIndex(
                name: "IX_bankcards_customerId",
                table: "bankcards",
                column: "customerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_branchcustomer_customerscustomerId",
                table: "branchcustomer",
                column: "customerscustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "accounts");

            migrationBuilder.DropTable(
                name: "bankcards");

            migrationBuilder.DropTable(
                name: "branchcustomer");

            migrationBuilder.DropTable(
                name: "branchs");

            migrationBuilder.DropTable(
                name: "customers");
        }
    }
}
