using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using SAA.Domain.Enums;

#nullable disable

namespace SAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarLotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .Annotation("Npgsql:Enum:audit_action", "contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:Enum:audit_action", "contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "lote",
                columns: table => new
                {
                    id_lot = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    perimeter_geom = table.Column<Polygon>(type: "geometry(Polygon,4326)", nullable: false),
                    area_hectares = table.Column<decimal>(type: "numeric(12,4)", precision: 12, scale: 4, nullable: false),
                    province_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    province_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    department_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    department_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    municipality_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    locality_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lote", x => x.id_lot);
                });

            migrationBuilder.CreateTable(
                name: "acceso_lote",
                columns: table => new
                {
                    id_access_lot = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    lot_id = table.Column<int>(type: "integer", nullable: false),
                    access_level = table.Column<NivelAcceso>(type: "access_level", nullable: false),
                    granted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    granted_by = table.Column<int>(type: "integer", nullable: false),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_acceso_lote", x => x.id_access_lot);
                    table.ForeignKey(
                        name: "FK_acceso_lote_lote_lot_id",
                        column: x => x.lot_id,
                        principalTable: "lote",
                        principalColumn: "id_lot",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_acceso_lote_usuario_granted_by",
                        column: x => x.granted_by,
                        principalTable: "usuario",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_acceso_lote_usuario_user_id",
                        column: x => x.user_id,
                        principalTable: "usuario",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_acceso_lote_granted_by",
                table: "acceso_lote",
                column: "granted_by");

            migrationBuilder.CreateIndex(
                name: "IX_acceso_lote_lot_id",
                table: "acceso_lote",
                column: "lot_id");

            migrationBuilder.CreateIndex(
                name: "IX_acceso_lote_user_id_lot_id",
                table: "acceso_lote",
                columns: new[] { "user_id", "lot_id" },
                unique: true,
                filter: "revoked_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_lote_is_active",
                table: "lote",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_lote_perimeter_geom",
                table: "lote",
                column: "perimeter_geom")
                .Annotation("Npgsql:IndexMethod", "gist");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "acceso_lote");

            migrationBuilder.DropTable(
                name: "lote");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:audit_action", "contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:Enum:access_level", "asesor,lectura,propietario")
                .OldAnnotation("Npgsql:Enum:audit_action", "contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,lote_creado,lote_editado,lote_eliminado,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
        }
    }
}
