using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetTopologySuite.Geometries;
using SAA.Domain.Entities;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Tabla lote (Ilustración 7 del TFT). Diferencia con el diagrama: id_lot es int (no uuid),
/// igual que el resto de las tablas. perimeter_geom se restringe a polígonos en SRID 4326.
/// </summary>
public class LoteConfiguration : IEntityTypeConfiguration<Lote>
{
    public void Configure(EntityTypeBuilder<Lote> b)
    {
        b.ToTable("lote");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_lot");

        b.Property(x => x.Nombre).HasColumnName("name").HasMaxLength(Lote.LongitudMaximaNombre).IsRequired();

        // El Value Object se guarda como geometría: el conversor lo traduce en los dos sentidos
        var conversor = new ValueConverter<Perimetro, Polygon>(
            p => ConversionPerimetro.APolygon(p),
            g => ConversionPerimetro.APerimetro(g));
        b.Property(x => x.Perimetro)
            .HasColumnName("perimeter_geom")
            .HasColumnType($"geometry(Polygon,{ConversionPerimetro.Srid})")
            .HasConversion(conversor)
            .IsRequired();

        b.Property(x => x.SuperficieHectareas).HasColumnName("area_hectares").HasPrecision(12, 4).IsRequired();

        b.Property(x => x.ProvinciaCodigo).HasColumnName("province_code").HasMaxLength(10);
        b.Property(x => x.ProvinciaNombre).HasColumnName("province_name").HasMaxLength(100);
        b.Property(x => x.DepartamentoCodigo).HasColumnName("department_code").HasMaxLength(20);
        b.Property(x => x.DepartamentoNombre).HasColumnName("department_name").HasMaxLength(150);
        b.Property(x => x.MunicipioNombre).HasColumnName("municipality_name").HasMaxLength(150);
        b.Property(x => x.LocalidadNombre).HasColumnName("locality_name").HasMaxLength(150);

        b.Property(x => x.EstaActivo).HasColumnName("is_active").IsRequired();
        b.Property(x => x.CreadoEn).HasColumnName("created_at").IsRequired();
        b.Property(x => x.ActualizadoEn).HasColumnName("updated_at").IsRequired();

        // Accesos: EF usa el campo privado _accesos (la colección pública es de solo lectura)
        b.HasMany(x => x.Accesos).WithOne(a => a.Lote)
            .HasForeignKey(a => a.LoteId)
            .OnDelete(DeleteBehavior.Restrict); // los lotes no se borran físicamente

        // Índice espacial GIST: lo usan las consultas geográficas (por ejemplo, el monitoreo climático)
        b.HasIndex(x => x.Perimetro).HasMethod("gist");
        b.HasIndex(x => x.EstaActivo);
    }
}
