using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OeeMonitor.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Users : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "classified_by_user_id",
                table: "downtimes",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "is_active", "password_hash", "role", "username" },
                values: new object[,]
                {
                    { 1, true, "AQAAAAIAAYagAAAAEE0llU/E/pAQ+SqlBZN3GN8ie5SVkcD5NgpovlEue2eixE0VLzuYo0dWQ9DJOWqYgQ==", "Operator", "operador" },
                    { 2, true, "AQAAAAIAAYagAAAAEG8DrlAVHCHNKoLMJHH/GGSs2O3X0j/e8+lIrC+zcU8grbg/Cimgo7990S8fADwtDA==", "Supervisor", "supervisor" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_machine_events_recorded_by_user_id",
                table: "machine_events",
                column: "recorded_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_downtimes_classified_by_user_id",
                table: "downtimes",
                column: "classified_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_username",
                table: "users",
                column: "username",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_downtimes_users_classified_by_user_id",
                table: "downtimes",
                column: "classified_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_machine_events_users_recorded_by_user_id",
                table: "machine_events",
                column: "recorded_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_downtimes_users_classified_by_user_id",
                table: "downtimes");

            migrationBuilder.DropForeignKey(
                name: "fk_machine_events_users_recorded_by_user_id",
                table: "machine_events");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropIndex(
                name: "ix_machine_events_recorded_by_user_id",
                table: "machine_events");

            migrationBuilder.DropIndex(
                name: "ix_downtimes_classified_by_user_id",
                table: "downtimes");

            migrationBuilder.DropColumn(
                name: "classified_by_user_id",
                table: "downtimes");
        }
    }
}
