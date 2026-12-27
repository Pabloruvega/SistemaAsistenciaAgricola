using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarUmbralesClimaticos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "umbral_calor_c",
                table: "tipo_cultivo",
                type: "numeric(4,1)",
                precision: 4,
                scale: 1,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "umbral_helada_c",
                table: "tipo_cultivo",
                type: "numeric(4,1)",
                precision: 4,
                scale: 1,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "tipo_cultivo",
                keyColumn: "id_crop_type",
                keyValue: 1,
                columns: new[] { "umbral_calor_c", "umbral_helada_c" },
                values: new object[] { 35m, 3m });

            migrationBuilder.UpdateData(
                table: "tipo_cultivo",
                keyColumn: "id_crop_type",
                keyValue: 2,
                columns: new[] { "umbral_calor_c", "umbral_helada_c" },
                values: new object[] { 30m, null });

            migrationBuilder.UpdateData(
                table: "tipo_cultivo",
                keyColumn: "id_crop_type",
                keyValue: 3,
                columns: new[] { "umbral_calor_c", "umbral_helada_c" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "tipo_cultivo",
                keyColumn: "id_crop_type",
                keyValue: 4,
                columns: new[] { "umbral_calor_c", "umbral_helada_c" },
                values: new object[] { 35m, 3m });

            migrationBuilder.AddCheckConstraint(
                name: "ck_tipo_cultivo_umbrales",
                table: "tipo_cultivo",
                sql: "umbral_helada_c IS NULL OR umbral_calor_c IS NULL OR umbral_helada_c < umbral_calor_c");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_tipo_cultivo_umbrales",
                table: "tipo_cultivo");

            migrationBuilder.DropColumn(
                name: "umbral_calor_c",
                table: "tipo_cultivo");

            migrationBuilder.DropColumn(
                name: "umbral_helada_c",
                table: "tipo_cultivo");
        }
    }
}
