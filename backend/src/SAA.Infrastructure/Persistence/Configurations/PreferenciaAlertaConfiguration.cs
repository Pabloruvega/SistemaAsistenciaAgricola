using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Tabla preferencia_alerta (HU-13). No está en el modelo de datos del TFT: hay que agregarla.
/// Una fila por usuario y tipo de alerta; sin fila, el usuario recibe esa alerta por todos los canales.
/// </summary>
public class PreferenciaAlertaConfiguration : IEntityTypeConfiguration<PreferenciaAlerta>
{
    public void Configure(EntityTypeBuilder<PreferenciaAlerta> b)
    {
        b.ToTable("preferencia_alerta");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_alert_preference");
        b.Property(x => x.UsuarioId).HasColumnName("user_id").IsRequired();
        b.Property(x => x.Evento).HasColumnName("event_type").IsRequired();
        b.Property(x => x.Email).HasColumnName("email_enabled").IsRequired();
        b.Property(x => x.Push).HasColumnName("push_enabled").IsRequired();
        b.Property(x => x.ActualizadaEn).HasColumnName("updated_at").IsRequired();

        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.UsuarioId, x.Evento }).IsUnique().HasDatabaseName("ux_preferencia_alerta_usuario_evento");
    }
}
