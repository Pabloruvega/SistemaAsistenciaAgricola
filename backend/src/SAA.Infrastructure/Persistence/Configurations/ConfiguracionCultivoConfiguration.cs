using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Tabla configuracion_cultivo (Ilustración 10 del TFT). Diferencias con el diagrama:
///  - ids int (no uuid);
///  - no se guarda el ancho de bordo: lo delimita la distancia entre surcos (MarcoPlantacion);
///  - variedad_cultivo_id opcional (tabla variedad_cultivo, Fase 3).
/// Modalidad y riego se guardan como texto, igual que riego_recomendado en tipo_cultivo.
/// </summary>
public class ConfiguracionCultivoConfiguration : IEntityTypeConfiguration<ConfiguracionCultivo>
{
    public void Configure(EntityTypeBuilder<ConfiguracionCultivo> b)
    {
        b.ToTable("configuracion_cultivo", t =>
        {
            t.HasCheckConstraint("ck_configuracion_cultivo_mes", "estimated_start_month BETWEEN 1 AND 12");
            t.HasCheckConstraint("ck_configuracion_cultivo_distancias", "row_spacing_cm > 0 AND plant_spacing_cm > 0");
            t.HasCheckConstraint("ck_configuracion_cultivo_hileras", "rows_per_bed >= 1");
            t.HasCheckConstraint("ck_configuracion_cultivo_cinta", "drip_lines_per_bed BETWEEN 0 AND 2");
        });

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_crop_configuration");
        b.Property(x => x.CicloId).HasColumnName("cycle_id").IsRequired();
        b.HasIndex(x => x.CicloId).IsUnique();

        b.Property(x => x.TipoCultivoId).HasColumnName("tipo_cultivo_id").IsRequired();
        b.Property(x => x.VariedadCultivoId).HasColumnName("variedad_cultivo_id");
        b.Property(x => x.Modalidad).HasColumnName("sowing_mode").HasConversion<string>().HasMaxLength(20).IsRequired();
        b.Property(x => x.MesEstimadoInicio).HasColumnName("estimated_start_month").IsRequired();

        b.Property(x => x.DistanciaEntreSurcosCm).HasColumnName("row_spacing_cm").HasPrecision(6, 2).IsRequired();
        b.Property(x => x.DistanciaEntrePlantasCm).HasColumnName("plant_spacing_cm").HasPrecision(6, 2).IsRequired();
        b.Property(x => x.HilerasPorBordo).HasColumnName("rows_per_bed").IsRequired();
        b.Property(x => x.Riego).HasColumnName("irrigation_type").HasConversion<string>().HasMaxLength(10).IsRequired();
        b.Property(x => x.LineasCintaPorBordo).HasColumnName("drip_lines_per_bed").IsRequired();

        b.Ignore(x => x.Marco);
        b.Ignore(x => x.AnchoBordoCm);

        b.HasOne<TipoCultivo>().WithMany()
            .HasForeignKey(x => x.TipoCultivoId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<VariedadCultivo>().WithMany()
            .HasForeignKey(x => x.VariedadCultivoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
