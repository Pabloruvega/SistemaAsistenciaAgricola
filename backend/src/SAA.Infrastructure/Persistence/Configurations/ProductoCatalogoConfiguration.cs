using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Tabla producto_catalogo (Ilustración 12 del TFT). Diferencia con el diagrama: id int (no uuid), como el resto.
/// product_type y default_unit usan los enums nativos product_type y measurement_unit (MapEnum en
/// InfrastructureServiceExtensions). El catálogo arranca vacío: lo carga el Super Administrador.
/// </summary>
public class ProductoCatalogoConfiguration : IEntityTypeConfiguration<ProductoCatalogo>
{
    public void Configure(EntityTypeBuilder<ProductoCatalogo> b)
    {
        b.ToTable("producto_catalogo");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_product_catalog");
        b.Property(x => x.NombreComercial).HasColumnName("commercial_name").HasMaxLength(ProductoCatalogo.LongitudMaximaNombre).IsRequired();
        b.Property(x => x.Tipo).HasColumnName("product_type").IsRequired();
        b.Property(x => x.UnidadPorDefecto).HasColumnName("default_unit").IsRequired();
        b.Property(x => x.Activo).HasColumnName("is_active").IsRequired();
        b.Property(x => x.CreadoEn).HasColumnName("created_at").IsRequired();

        // El nombre no se repite (la aplicación además compara sin distinguir mayúsculas)
        b.HasIndex(x => x.NombreComercial).IsUnique().HasDatabaseName("ux_producto_catalogo_nombre");
    }
}
