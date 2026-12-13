using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OeeMonitor.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class IdealCycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ideal_cycle_sec",
                table: "machines",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "machines",
                keyColumn: "id",
                keyValue: 1,
                column: "ideal_cycle_sec",
                value: 0.29999999999999999);

            migrationBuilder.UpdateData(
                table: "machines",
                keyColumn: "id",
                keyValue: 2,
                column: "ideal_cycle_sec",
                value: 0.29999999999999999);

            migrationBuilder.UpdateData(
                table: "machines",
                keyColumn: "id",
                keyValue: 3,
                column: "ideal_cycle_sec",
                value: 0.32000000000000001);

            migrationBuilder.UpdateData(
                table: "machines",
                keyColumn: "id",
                keyValue: 4,
                column: "ideal_cycle_sec",
                value: 0.28000000000000003);

            migrationBuilder.UpdateData(
                table: "machines",
                keyColumn: "id",
                keyValue: 5,
                column: "ideal_cycle_sec",
                value: 0.29999999999999999);

            migrationBuilder.UpdateData(
                table: "machines",
                keyColumn: "id",
                keyValue: 6,
                column: "ideal_cycle_sec",
                value: 0.29999999999999999);

            migrationBuilder.AddCheckConstraint(
                name: "ck_machines_ideal_cycle_sec_positive",
                table: "machines",
                sql: "ideal_cycle_sec > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_machines_ideal_cycle_sec_positive",
                table: "machines");

            migrationBuilder.DropColumn(
                name: "ideal_cycle_sec",
                table: "machines");
        }
    }
}
