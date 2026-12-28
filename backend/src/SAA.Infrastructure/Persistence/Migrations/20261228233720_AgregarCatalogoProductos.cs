using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using SAA.Domain.Enums;

#nullable disable

namespace SAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCatalogoProductos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .Annotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,producto_creado,producto_desactivado,producto_editado,producto_reactivado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .Annotation("Npgsql:Enum:climate_event", "calor_extremo,helada,lluvia_intensa,viento_fuerte")
                .Annotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .Annotation("Npgsql:Enum:measurement_unit", "kilos_por_hectarea,litros_por_hectarea")
                .Annotation("Npgsql:Enum:product_type", "fertilizante,fungicida,herbicida,insecticida,otro")
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .OldAnnotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .OldAnnotation("Npgsql:Enum:climate_event", "calor_extremo,helada,lluvia_intensa,viento_fuerte")
                .OldAnnotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "producto_catalogo",
                columns: table => new
                {
                    id_product_catalog = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    commercial_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    product_type = table.Column<TipoProducto>(type: "product_type", nullable: false),
                    default_unit = table.Column<UnidadMedida>(type: "measurement_unit", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_producto_catalogo", x => x.id_product_catalog);
                });

            migrationBuilder.CreateIndex(
                name: "ux_producto_catalogo_nombre",
                table: "producto_catalogo",
                column: "commercial_name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "producto_catalogo");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .Annotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .Annotation("Npgsql:Enum:climate_event", "calor_extremo,helada,lluvia_intensa,viento_fuerte")
                .Annotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .OldAnnotation("Npgsql:Enum:audit_action", "ciclo_iniciado,ciclo_planificado,configuracion_cultivo_modificada,contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,producto_creado,producto_desactivado,producto_editado,producto_reactivado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .OldAnnotation("Npgsql:Enum:climate_event", "calor_extremo,helada,lluvia_intensa,viento_fuerte")
                .OldAnnotation("Npgsql:Enum:cycle_status", "cosechado,en_curso,planificado")
                .OldAnnotation("Npgsql:Enum:measurement_unit", "kilos_por_hectarea,litros_por_hectarea")
                .OldAnnotation("Npgsql:Enum:product_type", "fertilizante,fungicida,herbicida,insecticida,otro")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
        }
    }
}
