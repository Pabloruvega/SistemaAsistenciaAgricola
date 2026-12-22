using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Mapeo de RegistroAuditoria a la tabla registro_auditoria (RNF13), según la Ilustración 16 del TFT.
/// Diferencia con el diagrama: los Id son int (no uuid), igual que el resto de las tablas del sistema.
/// La columna action usa el enum nativo audit_action, que se registra con MapEnum en
/// InfrastructureServiceExtensions (por eso acá no hace falta HasConversion).
/// </summary>
public class RegistroAuditoriaConfiguration : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> b)
    {
        b.ToTable("registro_auditoria");

        // Referencia en memoria para completar entity_id al guardar; no es una columna.
        // Va primero, antes de cualquier otra configuración de la entidad.
        b.Ignore(x => x.EntidadPendiente);

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_audit_record");

        // Puede ser null: por ejemplo, un intento de login con un correo que no existe
        b.Property(x => x.UsuarioId).HasColumnName("user_id");
        b.HasOne(x => x.Usuario).WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict); // la bitácora nunca se borra en cascada

        b.Property(x => x.Accion).HasColumnName("action").IsRequired();

        b.Property(x => x.TipoEntidad).HasColumnName("entity_type")
            .HasMaxLength(RegistroAuditoria.LongitudMaximaTipoEntidad).IsRequired();

        // Sin clave foránea: puede apuntar a un usuario, un lote, un ciclo…
        b.Property(x => x.EntidadId).HasColumnName("entity_id");

        b.Property(x => x.Momento).HasColumnName("timestamp").IsRequired();

        b.Property(x => x.Detalles).HasColumnName("details").HasColumnType("jsonb").IsRequired();

        // Consultas habituales: lo más reciente primero, por usuario y por acción
        b.HasIndex(x => x.Momento).IsDescending();
        b.HasIndex(x => x.UsuarioId);
        b.HasIndex(x => x.Accion);
    }
}
