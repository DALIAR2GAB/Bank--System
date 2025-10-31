using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Banksystem.Migrations
{
    /// <inheritdoc />
    public partial class dalia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_accounts_customerId",
                table: "accounts");

            migrationBuilder.CreateIndex(
                name: "IX_accounts_customerId",
                table: "accounts",
                column: "customerId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_accounts_customerId",
                table: "accounts");

            migrationBuilder.CreateIndex(
                name: "IX_accounts_customerId",
                table: "accounts",
                column: "customerId");
        }
    }
}
