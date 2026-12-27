using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Tabla alerta_climatica (Ilustración 11 del TFT). Diferencias con el diagrama: ids int (no uuid),
/// cycle_id para no repetir alertas dentro de un mismo ciclo, y los indicadores de envío por canal como
/// fecha y hora (email_sent_at, push_sent_at) en lugar de verdadero/falso.
/// event_type usa el enum nativo climate_event (MapEnum en InfrastructureServiceExtensions).
/// </summary>
public class AlertaClimaticaConfiguration : IEntityTypeConfiguration<AlertaClimatica>
{
    public void Configure(EntityTypeBuilder<AlertaClimatica> b)
    {
        b.ToTable("alerta_climatica");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_climate_alert");
        b.Property(x => x.LoteId).HasColumnName("lot_id").IsRequired();
        b.Property(x => x.CicloId).HasColumnName("cycle_id").IsRequired();
        b.Property(x => x.Evento).HasColumnName("event_type").IsRequired();
        b.Property(x => x.FechaEvento).HasColumnName("event_date").IsRequired();
        b.Property(x => x.ValorPronosticado).HasColumnName("forecast_value").HasPrecision(6, 1).IsRequired();
        b.Property(x => x.Umbral).HasColumnName("threshold").HasPrecision(6, 1).IsRequired();
        b.Property(x => x.AccionRecomendada).HasColumnName("recommended_action").HasMaxLength(500).IsRequired();
        b.Property(x => x.Proveedor).HasColumnName("provider").HasMaxLength(50).IsRequired();
        b.Property(x => x.SnapshotMeteorologico).HasColumnName("weather_snapshot").HasColumnType("jsonb").IsRequired();
        b.Property(x => x.DetectadaEn).HasColumnName("detected_at").IsRequired();
        b.Property(x => x.EmailEnviadoEn).HasColumnName("email_sent_at");
        b.Property(x => x.PushEnviadoEn).HasColumnName("push_sent_at");

        b.HasOne<Lote>().WithMany().HasForeignKey(x => x.LoteId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<CicloProductivo>().WithMany().HasForeignKey(x => x.CicloId).OnDelete(DeleteBehavior.Restrict);

        // Una alerta por ciclo, evento y día: el monitoreo corre cada 30 minutos y no debe repetir el aviso
        b.HasIndex(x => new { x.CicloId, x.Evento, x.FechaEvento }).IsUnique().HasDatabaseName("ux_alerta_climatica_ciclo_evento_dia");
        // Listado por lote, de la más reciente a la más antigua (RNF23)
        b.HasIndex(x => new { x.LoteId, x.DetectadaEn }).HasDatabaseName("ix_alerta_climatica_lote_fecha");
    }
}
