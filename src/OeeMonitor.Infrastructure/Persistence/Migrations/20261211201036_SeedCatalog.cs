using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OeeMonitor.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "lines",
                columns: new[] { "id", "constraint_machine_id", "is_active", "minor_stop_threshold_sec", "name" },
                values: new object[,]
                {
                    { 1, null, true, 120, "Inyección A" },
                    { 2, null, true, 120, "Inyección B" }
                });

            migrationBuilder.InsertData(
                table: "machines",
                columns: new[] { "id", "code", "is_active", "line_id", "name" },
                values: new object[] { 6, "PR-06", false, null, "Prensa 6" });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "id", "is_active", "name", "sku" },
                values: new object[,]
                {
                    { 1, true, "Tapa 28 mm", "TAP-28MM" },
                    { 2, true, "Tapa 38 mm", "TAP-38MM" },
                    { 3, true, "Preforma 500 ml", "PRE-500" }
                });

            migrationBuilder.InsertData(
                table: "machines",
                columns: new[] { "id", "code", "is_active", "line_id", "name" },
                values: new object[,]
                {
                    { 1, "PR-01", true, 1, "Prensa 1" },
                    { 2, "PR-02", true, 1, "Prensa 2" },
                    { 3, "PR-03", true, 1, "Prensa 3" },
                    { 4, "PR-04", true, 2, "Prensa 4" },
                    { 5, "PR-05", true, 2, "Prensa 5" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "machines",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "machines",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "machines",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "machines",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "machines",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "machines",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "lines",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "lines",
                keyColumn: "id",
                keyValue: 2);
        }
    }
}
