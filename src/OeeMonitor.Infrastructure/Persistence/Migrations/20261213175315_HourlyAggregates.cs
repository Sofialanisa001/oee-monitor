using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OeeMonitor.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class HourlyAggregates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "hourly_aggregates",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    machine_id = table.Column<int>(type: "integer", nullable: false),
                    hour_start = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    shift_id = table.Column<int>(type: "integer", nullable: true),
                    shift_date = table.Column<DateOnly>(type: "date", nullable: true),
                    planned_sec = table.Column<int>(type: "integer", nullable: false),
                    downtime_sec = table.Column<int>(type: "integer", nullable: false),
                    total_count = table.Column<int>(type: "integer", nullable: false),
                    bad_count = table.Column<int>(type: "integer", nullable: false),
                    calculated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_hourly_aggregates", x => x.id);
                    table.CheckConstraint("ck_hourly_aggregates_counts", "total_count >= 0 AND bad_count >= 0");
                    table.CheckConstraint("ck_hourly_aggregates_downtime_sec", "downtime_sec BETWEEN 0 AND planned_sec");
                    table.CheckConstraint("ck_hourly_aggregates_planned_sec", "planned_sec BETWEEN 0 AND 3600");
                    table.ForeignKey(
                        name: "fk_hourly_aggregates_machines_machine_id",
                        column: x => x.machine_id,
                        principalTable: "machines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_hourly_aggregates_shifts_shift_id",
                        column: x => x.shift_id,
                        principalTable: "shifts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_hourly_aggregates_machine_id_hour_start",
                table: "hourly_aggregates",
                columns: new[] { "machine_id", "hour_start" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_hourly_aggregates_shift_id",
                table: "hourly_aggregates",
                column: "shift_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "hourly_aggregates");
        }
    }
}
