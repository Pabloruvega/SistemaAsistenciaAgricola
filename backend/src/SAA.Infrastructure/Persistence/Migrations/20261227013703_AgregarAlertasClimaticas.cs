using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using SAA.Domain.Enums;

#nullable disable

namespace SAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAlertasClimaticas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .Annotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .Annotation("Npgsql:Enum:climate_event", "calor_extremo,helada,lluvia_intensa,viento_fuerte")
                .Annotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .OldAnnotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .OldAnnotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "alerta_climatica",
                columns: table => new
                {
                    id_climate_alert = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    lot_id = table.Column<int>(type: "integer", nullable: false),
                    cycle_id = table.Column<int>(type: "integer", nullable: false),
                    event_type = table.Column<TipoEventoClimatico>(type: "climate_event", nullable: false),
                    event_date = table.Column<DateOnly>(type: "date", nullable: false),
                    forecast_value = table.Column<decimal>(type: "numeric(6,1)", precision: 6, scale: 1, nullable: false),
                    threshold = table.Column<decimal>(type: "numeric(6,1)", precision: 6, scale: 1, nullable: false),
                    recommended_action = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    provider = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    weather_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    detected_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    email_sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    push_sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alerta_climatica", x => x.id_climate_alert);
                    table.ForeignKey(
                        name: "FK_alerta_climatica_ciclo_productivo_cycle_id",
                        column: x => x.cycle_id,
                        principalTable: "ciclo_productivo",
                        principalColumn: "id_production_cycle",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_alerta_climatica_lote_lot_id",
                        column: x => x.lot_id,
                        principalTable: "lote",
                        principalColumn: "id_lot",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_alerta_climatica_lote_fecha",
                table: "alerta_climatica",
                columns: new[] { "lot_id", "detected_at" });

            migrationBuilder.CreateIndex(
                name: "ux_alerta_climatica_ciclo_evento_dia",
                table: "alerta_climatica",
                columns: new[] { "cycle_id", "event_type", "event_date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "alerta_climatica");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .Annotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .Annotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .OldAnnotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .OldAnnotation("Npgsql:Enum:climate_event", "calor_extremo,helada,lluvia_intensa,viento_fuerte")
                .OldAnnotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
        }
    }
}
