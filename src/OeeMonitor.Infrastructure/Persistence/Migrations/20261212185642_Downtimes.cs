using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OeeMonitor.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Downtimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "downtime_reasons",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    loss_category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_planned = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_downtime_reasons", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "downtimes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    machine_id = table.Column<int>(type: "integer", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    reason_id = table.Column<int>(type: "integer", nullable: true),
                    classified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_downtimes", x => x.id);
                    table.CheckConstraint("ck_downtimes_ended_after_started", "ended_at IS NULL OR ended_at > started_at");
                    table.ForeignKey(
                        name: "fk_downtimes_downtime_reasons_reason_id",
                        column: x => x.reason_id,
                        principalTable: "downtime_reasons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_downtimes_machines_machine_id",
                        column: x => x.machine_id,
                        principalTable: "machines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "downtime_reasons",
                columns: new[] { "id", "code", "is_active", "is_planned", "loss_category", "name" },
                values: new object[,]
                {
                    { 1, "AVR-MEC", true, false, "Breakdown", "Falla mecánica" },
                    { 2, "AVR-ELE", true, false, "Breakdown", "Falla eléctrica" },
                    { 3, "CAM-MOL", true, true, "Setup", "Cambio de molde" },
                    { 4, "SIN-MAT", true, false, "Starved", "Falta de material" },
                    { 5, "BLQ-SIG", true, false, "Blocked", "Bloqueo por proceso siguiente" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_downtime_reasons_code",
                table: "downtime_reasons",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_downtimes_machine_id_started_at",
                table: "downtimes",
                columns: new[] { "machine_id", "started_at" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_downtimes_reason_id",
                table: "downtimes",
                column: "reason_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "downtimes");

            migrationBuilder.DropTable(
                name: "downtime_reasons");
        }
    }
}
