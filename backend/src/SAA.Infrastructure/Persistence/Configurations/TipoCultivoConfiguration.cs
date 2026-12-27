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
            t.HasCheckConstraint("ck_tipo_cultivo_umbrales",
                "umbral_helada_c IS NULL OR umbral_calor_c IS NULL OR umbral_helada_c < umbral_calor_c");
        });

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_crop_type");
        b.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Nombre).IsUnique();
        b.Property(x => x.NombreCientifico).HasColumnName("nombre_cientifico").HasMaxLength(150);

        b.Property(x => x.CicloVegetativoDias).HasColumnName("ciclo_vegetativo_dias");
        b.Property(x => x.VariacionCicloDias).HasColumnName("variacion_ciclo_dias");

        b.Property(x => x.DistanciaEntreSurcosRecomendadaCm).HasColumnName("distancia_surcos_cm").HasPrecision(6, 2);
        b.Property(x => x.DistanciaEntrePlantasRecomendadaCm).HasColumnName("distancia_plantas_cm").HasPrecision(6, 2);
        b.Property(x => x.HilerasPorBordoRecomendadas).HasColumnName("hileras_por_bordo");

        b.Property(x => x.RiegoRecomendado).HasColumnName("riego_recomendado").HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.DistanciaEntreGoterosRecomendadaCm).HasColumnName("distancia_goteros_cm").HasPrecision(6, 2);
        b.Property(x => x.LineasCintaPorBordoRecomendadas).HasColumnName("lineas_cinta_por_bordo");

        // Campos para el cálculo de kg de semilla (en el ajo, el "peso de mil semillas" es el de mil dientes)
        b.Property(x => x.PesoMilSemillasG).HasColumnName("peso_mil_semillas_g").HasPrecision(8, 3);
        b.Property(x => x.PoderGerminativoPct).HasColumnName("poder_germinativo_pct").HasPrecision(5, 2);

        b.Property(x => x.RendimientoTipicoKgHa).HasColumnName("rendimiento_tipico_kg_ha").HasPrecision(10, 2);

        // integer[] nativo de PostgreSQL (valid_start_months en el modelo del TFT)
        b.Property(x => x.MesesInicioValidos).HasColumnName("meses_inicio_validos").IsRequired();
        // Por defecto true en la base; el centinela true hace que EF envíe false de forma explícita
        b.Property(x => x.Activo).HasColumnName("activo").HasDefaultValue(true).HasSentinel(true);

        // Sensibilidad climática (Fase 4). Nulo = sin umbral propio para ese riesgo.
        b.Property(x => x.UmbralHeladaC).HasColumnName("umbral_helada_c").HasPrecision(4, 1);
        b.Property(x => x.UmbralCalorC).HasColumnName("umbral_calor_c").HasPrecision(4, 1);

        b.Ignore(x => x.PermiteCalcularKgSemilla);

        // Catálogo inicial (Fase 3). Valores tomados de documentos del INTA y ensayos de Cuyo;
        // el detalle de cada fuente y los datos sin fuente INTA están en el documento
        // "Catálogo de cultivos — valores del INTA". Son orientativos: conviene que los valide
        // un ingeniero agrónomo. La alfalfa queda para una versión futura.
        // Umbrales climáticos (Fase 4), sección "Umbrales climáticos" del mismo documento:
        //   helada 3 °C de mínima del aire = helada agrometeorológica del INTA (≈ 0 °C a nivel del suelo);
        //   calor: 35 °C tomate (retrasa la floración, UNLP), 30 °C cebolla (baja el crecimiento, UNLu),
        //   35 °C zapallo PROVISORIO (sin fuente diaria directa). Cebolla y ajo toleran heladas: sin umbral.
        b.HasData(
            // Tomate para industria: PACIT 2018-2019 (INTA EEA La Consulta y Asociación Tomate 2000).
            // Camas a 1,5 m, plantines a 25 cm, una cinta con goteros a 30 cm (Carpintería, San Juan).
            // Ciclo: 115 a 127 días del trasplante a la cosecha. Rendimiento: promedio de San Juan 2018-2019.
            new
            {
                Id = 1, Nombre = "Tomate para industria", NombreCientifico = (string?)"Solanum lycopersicum",
                CicloVegetativoDias = 120, VariacionCicloDias = 7,
                DistanciaEntreSurcosRecomendadaCm = 150m, DistanciaEntrePlantasRecomendadaCm = 25m, HilerasPorBordoRecomendadas = 1,
                RiegoRecomendado = TipoRiego.Goteo, DistanciaEntreGoterosRecomendadaCm = (decimal?)30m, LineasCintaPorBordoRecomendadas = (int?)1,
                PesoMilSemillasG = (decimal?)null, PoderGerminativoPct = (decimal?)null, // se implanta por trasplante
                RendimientoTipicoKgHa = 89_800m,
                MesesInicioValidos = new[] { 9, 10, 11 }, Activo = true,
                UmbralHeladaC = (decimal?)3m, UmbralCalorC = (decimal?)35m
            },
            // Cebolla: marco de INTA EEA Valle Inferior (surcos a 0,80 m, 4 hileras, 10 cm; 500.000 plantas/ha)
            // y 250 semillas por gramo. Ciclo, poder germinativo, rendimiento y riego NO son del INTA de Cuyo.
            new
            {
                Id = 2, Nombre = "Cebolla", NombreCientifico = (string?)"Allium cepa",
                CicloVegetativoDias = 240, VariacionCicloDias = 20,
                DistanciaEntreSurcosRecomendadaCm = 80m, DistanciaEntrePlantasRecomendadaCm = 10m, HilerasPorBordoRecomendadas = 4,
                RiegoRecomendado = TipoRiego.Surco, DistanciaEntreGoterosRecomendadaCm = (decimal?)null, LineasCintaPorBordoRecomendadas = (int?)null,
                PesoMilSemillasG = (decimal?)4m, PoderGerminativoPct = (decimal?)85m,
                RendimientoTipicoKgHa = 38_000m,
                MesesInicioValidos = new[] { 2, 3, 4, 5 }, Activo = true,
                UmbralHeladaC = (decimal?)null, UmbralCalorC = (decimal?)30m
            },
            // Ajo: Producción de ajo (Ediciones INTA, 2022). Líneas a 50 cm y 8 cm entre dientes (250.000/ha),
            // dientes de 6 a 8 g, riego por surco, promedio de la zona productora 10 a 12 t/ha.
            // Sin poder germinativo (el manual no da la brotación): el sistema no calcula los kg de dientes.
            new
            {
                Id = 3, Nombre = "Ajo", NombreCientifico = (string?)"Allium sativum",
                CicloVegetativoDias = 240, VariacionCicloDias = 15,
                DistanciaEntreSurcosRecomendadaCm = 50m, DistanciaEntrePlantasRecomendadaCm = 8m, HilerasPorBordoRecomendadas = 1,
                RiegoRecomendado = TipoRiego.Surco, DistanciaEntreGoterosRecomendadaCm = (decimal?)null, LineasCintaPorBordoRecomendadas = (int?)null,
                PesoMilSemillasG = (decimal?)7_000m, PoderGerminativoPct = (decimal?)null,
                RendimientoTipicoKgHa = 11_000m,
                MesesInicioValidos = new[] { 2, 3, 4 }, Activo = true,
                UmbralHeladaC = (decimal?)null, UmbralCalorC = (decimal?)null
            },
            // Zapallo anco: Poggi, Gaviola y Della Gaspera (2014), INTA EEA La Consulta.
            // 2,5 m entre surcos y 1 m entre plantas, riego por surco, 112 g cada mil semillas,
            // 80 % de germinación (mínimo comercial), siembra a mediados de noviembre y cosecha en abril.
            new
            {
                Id = 4, Nombre = "Zapallo anco", NombreCientifico = (string?)"Cucurbita moschata",
                CicloVegetativoDias = 150, VariacionCicloDias = 15,
                DistanciaEntreSurcosRecomendadaCm = 250m, DistanciaEntrePlantasRecomendadaCm = 100m, HilerasPorBordoRecomendadas = 1,
                RiegoRecomendado = TipoRiego.Surco, DistanciaEntreGoterosRecomendadaCm = (decimal?)null, LineasCintaPorBordoRecomendadas = (int?)null,
                PesoMilSemillasG = (decimal?)112m, PoderGerminativoPct = (decimal?)80m,
                RendimientoTipicoKgHa = 26_000m,
                MesesInicioValidos = new[] { 11 }, Activo = true,
                UmbralHeladaC = (decimal?)3m, UmbralCalorC = (decimal?)35m
            });
    }
}
