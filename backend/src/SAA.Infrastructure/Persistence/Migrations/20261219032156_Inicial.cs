using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "tipo_cultivo",
                columns: table => new
                {
                    id_crop_type = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ciclo_vegetativo_dias = table.Column<int>(type: "integer", nullable: false),
                    variacion_ciclo_dias = table.Column<int>(type: "integer", nullable: false),
                    distancia_surcos_cm = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    distancia_plantas_cm = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    hileras_por_bordo = table.Column<int>(type: "integer", nullable: false),
                    riego_recomendado = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    distancia_goteros_cm = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    lineas_cinta_por_bordo = table.Column<int>(type: "integer", nullable: true),
                    peso_mil_semillas_g = table.Column<decimal>(type: "numeric(8,3)", precision: 8, scale: 3, nullable: true),
                    poder_germinativo_pct = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    rendimiento_tipico_kg_ha = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipo_cultivo", x => x.id_crop_type);
                    table.CheckConstraint("ck_tipo_cultivo_peso_mil_semillas", "peso_mil_semillas_g IS NULL OR peso_mil_semillas_g > 0");
                    table.CheckConstraint("ck_tipo_cultivo_poder_germinativo", "poder_germinativo_pct IS NULL OR (poder_germinativo_pct > 0 AND poder_germinativo_pct <= 100)");
                });

            migrationBuilder.InsertData(
                table: "tipo_cultivo",
                columns: new[] { "id_crop_type", "ciclo_vegetativo_dias", "distancia_goteros_cm", "distancia_plantas_cm", "distancia_surcos_cm", "hileras_por_bordo", "lineas_cinta_por_bordo", "nombre", "peso_mil_semillas_g", "poder_germinativo_pct", "rendimiento_tipico_kg_ha", "riego_recomendado", "variacion_ciclo_dias" },
                values: new object[] { 1, 120, 30m, 30m, 150m, 1, 1, "Cultivo de ejemplo", 4m, 80m, 1000m, "Goteo", 10 });

            migrationBuilder.CreateIndex(
                name: "IX_tipo_cultivo_nombre",
                table: "tipo_cultivo",
                column: "nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tipo_cultivo");
        }
    }
}
