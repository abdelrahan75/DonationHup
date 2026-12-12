using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DonationHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Sprint3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Donations_DonorUserId",
                table: "Donations");

            migrationBuilder.CreateSequence(
                name: "ReceiptNumbers");

            migrationBuilder.CreateIndex(
                name: "IX_Donations_DonorUserId_CreatedAt",
                table: "Donations",
                columns: new[] { "DonorUserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Donations_ReceiptNumber",
                table: "Donations",
                column: "ReceiptNumber",
                unique: true,
                filter: "[ReceiptNumber] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Donations_DonorUserId_CreatedAt",
                table: "Donations");

            migrationBuilder.DropIndex(
                name: "IX_Donations_ReceiptNumber",
                table: "Donations");

            migrationBuilder.DropSequence(
                name: "ReceiptNumbers");

            migrationBuilder.CreateIndex(
                name: "IX_Donations_DonorUserId",
                table: "Donations",
                column: "DonorUserId");
        }
    }
}
