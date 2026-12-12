using System;

using Microsoft.EntityFrameworkCore.Migrations;

using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OeeMonitor.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MachineEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "machine_events",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    source_event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    machine_id = table.Column<int>(type: "integer", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: true),
                    product_id = table.Column<int>(type: "integer", nullable: true),
                    recorded_by_user_id = table.Column<int>(type: "integer", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_machine_events", x => x.id);
                    table.CheckConstraint("ck_machine_events_product_id", "(type = 'ProductChanged' AND product_id IS NOT NULL) OR (type <> 'ProductChanged' AND product_id IS NULL)");
                    table.CheckConstraint("ck_machine_events_quantity", "(type IN ('Produced', 'Rejected') AND quantity IS NOT NULL AND quantity > 0) OR (type NOT IN ('Produced', 'Rejected') AND quantity IS NULL)");
                    table.ForeignKey(
                        name: "fk_machine_events_machines_machine_id",
                        column: x => x.machine_id,
                        principalTable: "machines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_machine_events_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_machine_events_machine_id_occurred_at",
                table: "machine_events",
                columns: new[] { "machine_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_machine_events_product_id",
                table: "machine_events",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_machine_events_source_event_id",
                table: "machine_events",
                column: "source_event_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "machine_events");
        }
    }
}