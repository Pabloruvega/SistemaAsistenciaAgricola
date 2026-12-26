using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Tabla ciclo_productivo (Ilustración 8 del TFT). Diferencias con el diagrama: ids int (no uuid) y
/// la variación de la fecha estimada de cosecha en días (HU-16 pide mostrar un rango).
/// status usa el enum nativo cycle_status (MapEnum en InfrastructureServiceExtensions).
/// </summary>
public class CicloProductivoConfiguration : IEntityTypeConfiguration<CicloProductivo>
{
    public void Configure(EntityTypeBuilder<CicloProductivo> b)
    {
        b.ToTable("ciclo_productivo", t =>
        {
            t.HasCheckConstraint("ck_ciclo_productivo_rendimiento", "projected_yield_kg IS NULL OR projected_yield_kg >= 0");
            t.HasCheckConstraint("ck_ciclo_productivo_variacion", "harvest_variation_days IS NULL OR harvest_variation_days >= 0");
        });

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_production_cycle");
        b.Property(x => x.LoteId).HasColumnName("lot_id").IsRequired();
        b.Property(x => x.Estado).HasColumnName("status").IsRequired();
        b.Property(x => x.FechaSiembra).HasColumnName("sowing_date");
        b.Property(x => x.FechaEstimadaCosecha).HasColumnName("estimated_harvest_date");
        b.Property(x => x.VariacionCosechaDias).HasColumnName("harvest_variation_days");
        b.Property(x => x.RendimientoProyectadoKg).HasColumnName("projected_yield_kg").HasPrecision(14, 2);
        b.Property(x => x.CreadoPorId).HasColumnName("created_by").IsRequired();
        b.Property(x => x.CreadoEn).HasColumnName("created_at").IsRequired();
        b.Property(x => x.ActualizadoEn).HasColumnName("updated_at").IsRequired();

        b.Ignore(x => x.EstaActivo);

        b.HasOne<Lote>().WithMany()
            .HasForeignKey(x => x.LoteId)
            .OnDelete(DeleteBehavior.Restrict); // los lotes no se borran físicamente

        b.HasOne<Usuario>().WithMany()
            .HasForeignKey(x => x.CreadoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        // 1:1 con la configuración: la FK está en configuracion_cultivo.cycle_id
        b.HasOne(x => x.Configuracion).WithOne()
            .HasForeignKey<ConfiguracionCultivo>(c => c.CicloId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Navigation(x => x.Configuracion).IsRequired();

        // Índice único parcial del TFT: un solo ciclo activo (planificado o en curso) por lote
        b.HasIndex(x => x.LoteId)
            .IsUnique()
            .HasFilter("status <> 'cosechado'")
            .HasDatabaseName("ux_ciclo_productivo_lote_activo");
    }
}
