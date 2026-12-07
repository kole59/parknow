using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkNow.Services.Migrations
{
    /// <inheritdoc />
    public partial class SeedPriceFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "Amount", "AmountReceived" },
                values: new object[] { 50.00m, 50.00m });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 54,
                column: "AppliedTariffSummary",
                value: "Dnevni maksimum × 1 (25,00 KM)");

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 64,
                column: "AppliedTariffSummary",
                value: "Dnevni maksimum × 1 (25,00 KM)");

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AppliedTariffSummary", "BasePrice", "TotalPrice" },
                values: new object[] { "Dnevni maksimum × 2 (25,00 KM)", 50.00m, 50.00m });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 130,
                column: "AppliedTariffSummary",
                value: "Dnevni maksimum × 1 (25,00 KM)");

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 141,
                column: "AppliedTariffSummary",
                value: "Dnevni maksimum × 1 (25,00 KM)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "Amount", "AmountReceived" },
                values: new object[] { 25.00m, 25.00m });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 54,
                column: "AppliedTariffSummary",
                value: "Aerodrom radni dan 24 h × 1,50 KM");

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 64,
                column: "AppliedTariffSummary",
                value: "Aerodrom radni dan 24 h × 1,50 KM");

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AppliedTariffSummary", "BasePrice", "TotalPrice" },
                values: new object[] { "Aerodrom radni dan 16 h × 1,50 KM, Aerodrom vikend 32 h × 1,20 KM", 25.00m, 25.00m });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 130,
                column: "AppliedTariffSummary",
                value: "Aerodrom radni dan 24 h × 1,50 KM");

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 141,
                column: "AppliedTariffSummary",
                value: "Aerodrom radni dan 24 h × 1,50 KM");
        }
    }
}
