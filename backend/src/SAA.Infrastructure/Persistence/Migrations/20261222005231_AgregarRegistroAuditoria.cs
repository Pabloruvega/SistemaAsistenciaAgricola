using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using SAA.Domain.Enums;

#nullable disable

namespace SAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarRegistroAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:audit_action", "contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "registro_auditoria",
                columns: table => new
                {
                    id_audit_record = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: true),
                    action = table.Column<AccionAuditoria>(type: "audit_action", nullable: false),
                    entity_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    entity_id = table.Column<int>(type: "integer", nullable: true),
                    timestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    details = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registro_auditoria", x => x.id_audit_record);
                    table.ForeignKey(
                        name: "FK_registro_auditoria_usuario_user_id",
                        column: x => x.user_id,
                        principalTable: "usuario",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_registro_auditoria_action",
                table: "registro_auditoria",
                column: "action");

            migrationBuilder.CreateIndex(
                name: "IX_registro_auditoria_timestamp",
                table: "registro_auditoria",
                column: "timestamp",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_registro_auditoria_user_id",
                table: "registro_auditoria",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "registro_auditoria");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .OldAnnotation("Npgsql:Enum:audit_action", "contrasena_cambiada,contrasena_restablecida,cuenta_activada,cuenta_bloqueada,email_cambiado,inicio_sesion_exitoso,inicio_sesion_fallido,perfil_actualizado,recuperacion_solicitada,super_administrador_inicial_creado,usuario_registrado")
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
        }
    }
}
