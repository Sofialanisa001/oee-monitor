using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OeeMonitor.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Shifts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "shifts",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_shifts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "shift_breaks",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    shift_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_shift_breaks", x => x.id);
                    table.ForeignKey(
                        name: "fk_shift_breaks_shifts_shift_id",
                        column: x => x.shift_id,
                        principalTable: "shifts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "shifts",
                columns: new[] { "id", "code", "end_time", "is_active", "name", "start_time" },
                values: new object[,]
                {
                    { 1, "T1", new TimeOnly(14, 0, 0), true, "Matutino", new TimeOnly(6, 0, 0) },
                    { 2, "T2", new TimeOnly(22, 0, 0), true, "Vespertino", new TimeOnly(14, 0, 0) },
                    { 3, "T3", new TimeOnly(6, 0, 0), true, "Nocturno", new TimeOnly(22, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "shift_breaks",
                columns: new[] { "id", "end_time", "name", "shift_id", "start_time" },
                values: new object[,]
                {
                    { 1, new TimeOnly(10, 30, 0), "Comida", 1, new TimeOnly(10, 0, 0) },
                    { 2, new TimeOnly(18, 30, 0), "Comida", 2, new TimeOnly(18, 0, 0) },
                    { 3, new TimeOnly(2, 30, 0), "Comida", 3, new TimeOnly(2, 0, 0) }
                });

            migrationBuilder.CreateIndex(
                name: "ix_shift_breaks_shift_id",
                table: "shift_breaks",
                column: "shift_id");

            migrationBuilder.CreateIndex(
                name: "ix_shifts_code",
                table: "shifts",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "shift_breaks");

            migrationBuilder.DropTable(
                name: "shifts");
        }
    }
}
