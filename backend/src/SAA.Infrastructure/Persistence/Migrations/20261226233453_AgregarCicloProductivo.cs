using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using SAA.Domain.Enums;

#nullable disable

namespace SAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCicloProductivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .Annotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .Annotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .OldAnnotation("Npgsql:Enum:audit_action", "contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "ciclo_productivo",
                columns: table => new
                {
                    id_production_cycle = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    lot_id = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<EstadoCiclo>(type: "cycle_status", nullable: false),
                    sowing_date = table.Column<DateOnly>(type: "date", nullable: true),
                    estimated_harvest_date = table.Column<DateOnly>(type: "date", nullable: true),
                    harvest_variation_days = table.Column<int>(type: "integer", nullable: true),
                    projected_yield_kg = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: true),
                    created_by = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ciclo_productivo", x => x.id_production_cycle);
                    table.CheckConstraint("ck_ciclo_productivo_rendimiento", "projected_yield_kg IS NULL OR projected_yield_kg >= 0");
                    table.CheckConstraint("ck_ciclo_productivo_variacion", "harvest_variation_days IS NULL OR harvest_variation_days >= 0");
                    table.ForeignKey(
                        name: "FK_ciclo_productivo_lote_lot_id",
                        column: x => x.lot_id,
                        principalTable: "lote",
                        principalColumn: "id_lot",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ciclo_productivo_usuario_created_by",
                        column: x => x.created_by,
                        principalTable: "usuario",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "configuracion_cultivo",
                columns: table => new
                {
                    id_crop_configuration = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cycle_id = table.Column<int>(type: "integer", nullable: false),
                    tipo_cultivo_id = table.Column<int>(type: "integer", nullable: false),
                    variedad_cultivo_id = table.Column<int>(type: "integer", nullable: true),
                    sowing_mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    estimated_start_month = table.Column<int>(type: "integer", nullable: false),
                    row_spacing_cm = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    plant_spacing_cm = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    rows_per_bed = table.Column<int>(type: "integer", nullable: false),
                    irrigation_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    drip_lines_per_bed = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuracion_cultivo", x => x.id_crop_configuration);
                    table.CheckConstraint("ck_configuracion_cultivo_cinta", "drip_lines_per_bed BETWEEN 0 AND 2");
                    table.CheckConstraint("ck_configuracion_cultivo_distancias", "row_spacing_cm > 0 AND plant_spacing_cm > 0");
                    table.CheckConstraint("ck_configuracion_cultivo_hileras", "rows_per_bed >= 1");
                    table.CheckConstraint("ck_configuracion_cultivo_mes", "estimated_start_month BETWEEN 1 AND 12");
                    table.ForeignKey(
                        name: "FK_configuracion_cultivo_ciclo_productivo_cycle_id",
                        column: x => x.cycle_id,
                        principalTable: "ciclo_productivo",
                        principalColumn: "id_production_cycle",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_configuracion_cultivo_tipo_cultivo_tipo_cultivo_id",
                        column: x => x.tipo_cultivo_id,
                        principalTable: "tipo_cultivo",
                        principalColumn: "id_crop_type",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_configuracion_cultivo_variedad_cultivo_variedad_cultivo_id",
                        column: x => x.variedad_cultivo_id,
                        principalTable: "variedad_cultivo",
                        principalColumn: "id_crop_variety",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ciclo_productivo_created_by",
                table: "ciclo_productivo",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "ux_ciclo_productivo_lote_activo",
                table: "ciclo_productivo",
                column: "lot_id",
                unique: true,
                filter: "status <> 'cosechado'");

            migrationBuilder.CreateIndex(
                name: "IX_configuracion_cultivo_cycle_id",
                table: "configuracion_cultivo",
                column: "cycle_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_configuracion_cultivo_tipo_cultivo_id",
                table: "configuracion_cultivo",
                column: "tipo_cultivo_id");

            migrationBuilder.CreateIndex(
                name: "IX_configuracion_cultivo_variedad_cultivo_id",
                table: "configuracion_cultivo",
                column: "variedad_cultivo_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "configuracion_cultivo");

            migrationBuilder.DropTable(
                name: "ciclo_productivo");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .Annotation("Npgsql:Enum:audit_action", "contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .OldAnnotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .OldAnnotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
        }
    }
}
