using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;
using SAA.Domain.Enums;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de TipoCultivo a la tabla tipo_cultivo con nombres de columna en snake_case.</summary>
public class TipoCultivoConfiguration : IEntityTypeConfiguration<TipoCultivo>
{
    public void Configure(EntityTypeBuilder<TipoCultivo> b)
    {
        b.ToTable("tipo_cultivo", t =>
        {
            t.HasCheckConstraint("ck_tipo_cultivo_poder_germinativo",
                "poder_germinativo_pct IS NULL OR (poder_germinativo_pct > 0 AND poder_germinativo_pct <= 100)");
            t.HasCheckConstraint("ck_tipo_cultivo_peso_mil_semillas",
                "peso_mil_semillas_g IS NULL OR peso_mil_semillas_g > 0");
        });

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_crop_type");
        b.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Nombre).IsUnique();

        b.Property(x => x.CicloVegetativoDias).HasColumnName("ciclo_vegetativo_dias");
        b.Property(x => x.VariacionCicloDias).HasColumnName("variacion_ciclo_dias");

        b.Property(x => x.DistanciaEntreSurcosRecomendadaCm).HasColumnName("distancia_surcos_cm").HasPrecision(6, 2);
        b.Property(x => x.DistanciaEntrePlantasRecomendadaCm).HasColumnName("distancia_plantas_cm").HasPrecision(6, 2);
        b.Property(x => x.HilerasPorBordoRecomendadas).HasColumnName("hileras_por_bordo");

        b.Property(x => x.RiegoRecomendado).HasColumnName("riego_recomendado").HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.DistanciaEntreGoterosRecomendadaCm).HasColumnName("distancia_goteros_cm").HasPrecision(6, 2);
        b.Property(x => x.LineasCintaPorBordoRecomendadas).HasColumnName("lineas_cinta_por_bordo");

        // Campos nuevos para el cálculo de kg de semilla
        b.Property(x => x.PesoMilSemillasG).HasColumnName("peso_mil_semillas_g").HasPrecision(8, 3);
        b.Property(x => x.PoderGerminativoPct).HasColumnName("poder_germinativo_pct").HasPrecision(5, 2);

        b.Property(x => x.RendimientoTipicoKgHa).HasColumnName("rendimiento_tipico_kg_ha").HasPrecision(10, 2);

        b.Ignore(x => x.PermiteCalcularKgSemilla);

        // Dato semilla de EJEMPLO para probar el simulador. Los valores son ilustrativos:
        // reemplazarlos por cultivos reales con parámetros validados por un ingeniero agrónomo.
        b.HasData(new
        {
            Id = 1,
            Nombre = "Cultivo de ejemplo",
            CicloVegetativoDias = 120,
            VariacionCicloDias = 10,
            DistanciaEntreSurcosRecomendadaCm = 150m,
            DistanciaEntrePlantasRecomendadaCm = 30m,
            HilerasPorBordoRecomendadas = 1,
            RiegoRecomendado = TipoRiego.Goteo,
            DistanciaEntreGoterosRecomendadaCm = (decimal?)30m,
            LineasCintaPorBordoRecomendadas = (int?)1,
            PesoMilSemillasG = (decimal?)4m,
            PoderGerminativoPct = (decimal?)80m,
            RendimientoTipicoKgHa = 1000m
        });
    }
}
