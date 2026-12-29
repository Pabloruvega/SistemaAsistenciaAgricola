using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using SAA.Domain.Enums;

#nullable disable

namespace SAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAplicaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "aplicacion",
                columns: table => new
                {
                    id_application = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cycle_id = table.Column<int>(type: "integer", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    dose = table.Column<decimal>(type: "numeric(10,4)", precision: 10, scale: 4, nullable: false),
                    unit = table.Column<UnidadMedida>(type: "measurement_unit", nullable: false),
                    application_date = table.Column<DateOnly>(type: "date", nullable: false),
                    observations = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    registered_by = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aplicacion", x => x.id_application);
                    table.CheckConstraint("ck_aplicacion_dosis", "dose > 0");
                    table.ForeignKey(
                        name: "FK_aplicacion_ciclo_productivo_cycle_id",
                        column: x => x.cycle_id,
                        principalTable: "ciclo_productivo",
                        principalColumn: "id_production_cycle",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_aplicacion_producto_catalogo_product_id",
                        column: x => x.product_id,
                        principalTable: "producto_catalogo",
                        principalColumn: "id_product_catalog",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_aplicacion_usuario_registered_by",
                        column: x => x.registered_by,
                        principalTable: "usuario",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_aplicacion_ciclo_fecha",
                table: "aplicacion",
                columns: new[] { "cycle_id", "application_date" });

            migrationBuilder.CreateIndex(
                name: "IX_aplicacion_product_id",
                table: "aplicacion",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_aplicacion_registered_by",
                table: "aplicacion",
                column: "registered_by");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "aplicacion");
        }
    }
}
