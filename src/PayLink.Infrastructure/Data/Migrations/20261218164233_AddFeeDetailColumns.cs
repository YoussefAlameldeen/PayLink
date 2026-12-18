using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayLink.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFeeDetailColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MinimumFee",
                table: "Fees",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TierAmountAbove",
                table: "Fees",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TierThreshold",
                table: "Fees",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinimumFee",
                table: "Fees");

            migrationBuilder.DropColumn(
                name: "TierAmountAbove",
                table: "Fees");

            migrationBuilder.DropColumn(
                name: "TierThreshold",
                table: "Fees");
        }
    }
}
