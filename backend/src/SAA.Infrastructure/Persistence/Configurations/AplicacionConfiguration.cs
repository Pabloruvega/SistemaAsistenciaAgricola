using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Tabla aplicacion (Ilustración 13 del TFT). Diferencias con el diagrama: id int (no uuid) y la columna
/// registered_by (quién la cargó), para que el historial sea trazable. unit usa el enum nativo measurement_unit.
/// </summary>
public class AplicacionConfiguration : IEntityTypeConfiguration<Aplicacion>
{
    public void Configure(EntityTypeBuilder<Aplicacion> b)
    {
        b.ToTable("aplicacion", t => t.HasCheckConstraint("ck_aplicacion_dosis", "dose > 0"));

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_application");
        b.Property(x => x.CicloId).HasColumnName("cycle_id").IsRequired();
        b.Property(x => x.ProductoId).HasColumnName("product_id").IsRequired();
        b.Property(x => x.Dosis).HasColumnName("dose").HasPrecision(10, 4).IsRequired();
        b.Property(x => x.Unidad).HasColumnName("unit").IsRequired();
        b.Property(x => x.FechaAplicacion).HasColumnName("application_date").IsRequired();
        b.Property(x => x.Observaciones).HasColumnName("observations").HasMaxLength(Aplicacion.LongitudMaximaObservaciones);
        b.Property(x => x.RegistradaPorId).HasColumnName("registered_by").IsRequired();
        b.Property(x => x.CreadoEn).HasColumnName("created_at").IsRequired();

        b.HasOne<CicloProductivo>().WithMany().HasForeignKey(x => x.CicloId).OnDelete(DeleteBehavior.Restrict);
        // Restrict: un producto con aplicaciones no se puede borrar (de todos modos solo se desactiva)
        b.HasOne<ProductoCatalogo>().WithMany().HasForeignKey(x => x.ProductoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.RegistradaPorId).OnDelete(DeleteBehavior.Restrict);

        // Listado del ciclo, de la más reciente a la más antigua (RNF04)
        b.HasIndex(x => new { x.CicloId, x.FechaAplicacion }).HasDatabaseName("ix_aplicacion_ciclo_fecha");
    }
}
