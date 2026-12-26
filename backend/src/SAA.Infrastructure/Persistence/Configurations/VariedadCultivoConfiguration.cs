using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Mapeo de VariedadCultivo a la tabla variedad_cultivo. Cada variedad pertenece a un cultivo del catálogo.
/// Ciclo, variación y rendimiento son opcionales: nulos significa "usar el valor del cultivo".
/// </summary>
public class VariedadCultivoConfiguration : IEntityTypeConfiguration<VariedadCultivo>
{
    public void Configure(EntityTypeBuilder<VariedadCultivo> b)
    {
        b.ToTable("variedad_cultivo", t =>
        {
            t.HasCheckConstraint("ck_variedad_cultivo_ciclo", "ciclo_vegetativo_dias IS NULL OR ciclo_vegetativo_dias > 0");
            t.HasCheckConstraint("ck_variedad_cultivo_variacion", "variacion_ciclo_dias IS NULL OR variacion_ciclo_dias >= 0");
            t.HasCheckConstraint("ck_variedad_cultivo_rendimiento", "rendimiento_tipico_kg_ha IS NULL OR rendimiento_tipico_kg_ha > 0");
        });

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_crop_variety");
        b.Property(x => x.TipoCultivoId).HasColumnName("tipo_cultivo_id");
        b.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        b.Property(x => x.Obtentor).HasColumnName("obtentor").HasMaxLength(100);
        b.Property(x => x.CicloVegetativoDias).HasColumnName("ciclo_vegetativo_dias");
        b.Property(x => x.VariacionCicloDias).HasColumnName("variacion_ciclo_dias");
        b.Property(x => x.RendimientoTipicoKgHa).HasColumnName("rendimiento_tipico_kg_ha").HasPrecision(10, 2);
        // Por defecto true en la base; el centinela true hace que EF envíe false de forma explícita
        b.Property(x => x.Activo).HasColumnName("activo").HasDefaultValue(true).HasSentinel(true);

        // Un cultivo no puede tener dos variedades con el mismo nombre
        b.HasIndex(x => new { x.TipoCultivoId, x.Nombre }).IsUnique();

        // Restrict: no se puede borrar un cultivo que tiene variedades (se desactiva en su lugar)
        b.HasOne<TipoCultivo>()
            .WithMany()
            .HasForeignKey(x => x.TipoCultivoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Variedades iniciales (Fase 3). Solo se cargan ciclo y rendimiento cuando hay una fuente;
        // el detalle está en el documento "Catálogo de cultivos — valores del INTA".
        // Los marcados "no es de San Juan" vienen de ensayos en Mendoza o San Luis, o de notas periodísticas.
        const string laConsulta = "INTA EEA La Consulta";
        b.HasData(
            // --- Tomate para industria (TipoCultivoId 1): PACIT 2018-2019 ---
            V(1, 1, "HM 1892", "Harris Moran", 115, 91_400m),     // ensayo en Carpintería, San Juan
            V(2, 1, "HM 7883", "Harris Moran", 113, null),        // ensayo en La Consulta (no es de San Juan)
            V(3, 1, "ISI 23804", "ISI Sementi", 117, null),       // ensayo en La Consulta (no es de San Juan)
            V(4, 1, "H 1301", "Heinz", 112, null),                // ensayo en La Consulta (no es de San Juan)

            // --- Cebolla (TipoCultivoId 2): testigos de los ensayos de cebolla en San Juan ---
            V(5, 2, "Angaco INTA", "INTA EEA San Juan", null, null),   // día corto
            V(6, 2, "Navideña INTA", laConsulta, null, null),          // día intermedio
            V(7, 2, "Valcatorce INTA", laConsulta, 245, null),         // día largo; siembra mayo, cosecha enero (Vigliola, 1998)
            V(8, 2, "Tonada INTA", laConsulta, null, null),            // día intermedio

            // --- Ajo (TipoCultivoId 3) ---
            V(9, 3, "Morado INTA", laConsulta, 230, null),       // guía INTA Córdoba, zona templada (no es de San Juan)
            V(10, 3, "Nieve INTA", laConsulta, null, 14_700m),   // promedio de dos ciclos en La Consulta (Lipinski)
            V(11, 3, "Unión", null, null, 14_750m),              // mismo ensayo
            V(12, 3, "Killa INTA", laConsulta, null, null),
            V(13, 3, "Sureño INTA", laConsulta, null, null),
            V(14, 3, "Rubí INTA", laConsulta, null, null),
            V(15, 3, "Gran Fuego INTA", laConsulta, null, null),
            V(16, 3, "Castaño INTA", laConsulta, null, null),
            V(17, 3, "Aylin INTA", "INTA", 240, null),           // ciclo vegetativo comercial (MAGyP, 2021)

            // --- Zapallo anco (TipoCultivoId 4) ---
            V(18, 4, "Frontera INTA", laConsulta, null, 33_013m),         // ensayo en Villa Mercedes, San Luis
            V(19, 4, "Cokena INTA", laConsulta, null, 28_957m),           // idem
            V(20, 4, "Dorado INTA", laConsulta, null, 24_015m),           // idem
            V(21, 4, "Cuyano INTA", laConsulta, null, null),
            V(22, 4, "Paquito INTA", laConsulta, null, null),
            V(23, 4, "Coquena Argentum INTA", laConsulta, 130, null),     // Diario de Cuyo (2015)
            V(24, 4, "Aconcagua INTA", laConsulta, null, null));          // híbrido para deshidratado
    }

    private static object V(int id, int tipoCultivoId, string nombre, string? obtentor, int? ciclo, decimal? rendimiento) => new
    {
        Id = id,
        TipoCultivoId = tipoCultivoId,
        Nombre = nombre,
        Obtentor = obtentor,
        CicloVegetativoDias = ciclo,
        VariacionCicloDias = (int?)null,
        RendimientoTipicoKgHa = rendimiento,
        Activo = true
    };
}
