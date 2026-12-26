using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCatalogoCultivos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "activo",
                table: "tipo_cultivo",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int[]>(
                name: "meses_inicio_validos",
                table: "tipo_cultivo",
                type: "integer[]",
                nullable: false,
                defaultValue: new int[0]);

            migrationBuilder.AddColumn<string>(
                name: "nombre_cientifico",
                table: "tipo_cultivo",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "variedad_cultivo",
                columns: table => new
                {
                    id_crop_variety = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tipo_cultivo_id = table.Column<int>(type: "integer", nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    obtentor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ciclo_vegetativo_dias = table.Column<int>(type: "integer", nullable: true),
                    variacion_ciclo_dias = table.Column<int>(type: "integer", nullable: true),
                    rendimiento_tipico_kg_ha = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_variedad_cultivo", x => x.id_crop_variety);
                    table.CheckConstraint("ck_variedad_cultivo_ciclo", "ciclo_vegetativo_dias IS NULL OR ciclo_vegetativo_dias > 0");
                    table.CheckConstraint("ck_variedad_cultivo_rendimiento", "rendimiento_tipico_kg_ha IS NULL OR rendimiento_tipico_kg_ha > 0");
                    table.CheckConstraint("ck_variedad_cultivo_variacion", "variacion_ciclo_dias IS NULL OR variacion_ciclo_dias >= 0");
                    table.ForeignKey(
                        name: "FK_variedad_cultivo_tipo_cultivo_tipo_cultivo_id",
                        column: x => x.tipo_cultivo_id,
                        principalTable: "tipo_cultivo",
                        principalColumn: "id_crop_type",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "tipo_cultivo",
                keyColumn: "id_crop_type",
                keyValue: 1,
                columns: new[] { "activo", "distancia_plantas_cm", "meses_inicio_validos", "nombre", "nombre_cientifico", "peso_mil_semillas_g", "poder_germinativo_pct", "rendimiento_tipico_kg_ha", "variacion_ciclo_dias" },
                values: new object[] { true, 25m, new[] { 9, 10, 11 }, "Tomate para industria", "Solanum lycopersicum", null, null, 89800m, 7 });

            migrationBuilder.InsertData(
                table: "tipo_cultivo",
                columns: new[] { "id_crop_type", "activo", "ciclo_vegetativo_dias", "distancia_goteros_cm", "distancia_plantas_cm", "distancia_surcos_cm", "hileras_por_bordo", "lineas_cinta_por_bordo", "meses_inicio_validos", "nombre", "nombre_cientifico", "peso_mil_semillas_g", "poder_germinativo_pct", "rendimiento_tipico_kg_ha", "riego_recomendado", "variacion_ciclo_dias" },
                values: new object[,]
                {
                    { 2, true, 240, null, 10m, 80m, 4, null, new[] { 2, 3, 4, 5 }, "Cebolla", "Allium cepa", 4m, 85m, 38000m, "Surco", 20 },
                    { 3, true, 240, null, 8m, 50m, 1, null, new[] { 2, 3, 4 }, "Ajo", "Allium sativum", 7000m, null, 11000m, "Surco", 15 },
                    { 4, true, 150, null, 100m, 250m, 1, null, new[] { 11 }, "Zapallo anco", "Cucurbita moschata", 112m, 80m, 26000m, "Surco", 15 }
                });

            migrationBuilder.InsertData(
                table: "variedad_cultivo",
                columns: new[] { "id_crop_variety", "activo", "ciclo_vegetativo_dias", "nombre", "obtentor", "rendimiento_tipico_kg_ha", "tipo_cultivo_id", "variacion_ciclo_dias" },
                values: new object[,]
                {
                    { 1, true, 115, "HM 1892", "Harris Moran", 91400m, 1, null },
                    { 2, true, 113, "HM 7883", "Harris Moran", null, 1, null },
                    { 3, true, 117, "ISI 23804", "ISI Sementi", null, 1, null },
                    { 4, true, 112, "H 1301", "Heinz", null, 1, null },
                    { 5, true, null, "Angaco INTA", "INTA EEA San Juan", null, 2, null },
                    { 6, true, null, "Navideña INTA", "INTA EEA La Consulta", null, 2, null },
                    { 7, true, 245, "Valcatorce INTA", "INTA EEA La Consulta", null, 2, null },
                    { 8, true, null, "Tonada INTA", "INTA EEA La Consulta", null, 2, null },
                    { 9, true, 230, "Morado INTA", "INTA EEA La Consulta", null, 3, null },
                    { 10, true, null, "Nieve INTA", "INTA EEA La Consulta", 14700m, 3, null },
                    { 11, true, null, "Unión", null, 14750m, 3, null },
                    { 12, true, null, "Killa INTA", "INTA EEA La Consulta", null, 3, null },
                    { 13, true, null, "Sureño INTA", "INTA EEA La Consulta", null, 3, null },
                    { 14, true, null, "Rubí INTA", "INTA EEA La Consulta", null, 3, null },
                    { 15, true, null, "Gran Fuego INTA", "INTA EEA La Consulta", null, 3, null },
                    { 16, true, null, "Castaño INTA", "INTA EEA La Consulta", null, 3, null },
                    { 17, true, 240, "Aylin INTA", "INTA", null, 3, null },
                    { 18, true, null, "Frontera INTA", "INTA EEA La Consulta", 33013m, 4, null },
                    { 19, true, null, "Cokena INTA", "INTA EEA La Consulta", 28957m, 4, null },
                    { 20, true, null, "Dorado INTA", "INTA EEA La Consulta", 24015m, 4, null },
                    { 21, true, null, "Cuyano INTA", "INTA EEA La Consulta", null, 4, null },
                    { 22, true, null, "Paquito INTA", "INTA EEA La Consulta", null, 4, null },
                    { 23, true, 130, "Coquena Argentum INTA", "INTA EEA La Consulta", null, 4, null },
                    { 24, true, null, "Aconcagua INTA", "INTA EEA La Consulta", null, 4, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_variedad_cultivo_tipo_cultivo_id_nombre",
                table: "variedad_cultivo",
                columns: new[] { "tipo_cultivo_id", "nombre" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "variedad_cultivo");

            migrationBuilder.DeleteData(
                table: "tipo_cultivo",
                keyColumn: "id_crop_type",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "tipo_cultivo",
                keyColumn: "id_crop_type",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "tipo_cultivo",
                keyColumn: "id_crop_type",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "activo",
                table: "tipo_cultivo");

            migrationBuilder.DropColumn(
                name: "meses_inicio_validos",
                table: "tipo_cultivo");

            migrationBuilder.DropColumn(
                name: "nombre_cientifico",
                table: "tipo_cultivo");

            migrationBuilder.UpdateData(
                table: "tipo_cultivo",
                keyColumn: "id_crop_type",
                keyValue: 1,
                columns: new[] { "distancia_plantas_cm", "nombre", "peso_mil_semillas_g", "poder_germinativo_pct", "rendimiento_tipico_kg_ha", "variacion_ciclo_dias" },
                values: new object[] { 30m, "Cultivo de ejemplo", 4m, 80m, 1000m, 10 });
        }
    }
}
