using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Constants;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de Rol a la tabla rol, con los cuatro roles del sistema precargados.</summary>
public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> b)
    {
        b.ToTable("rol");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_rol");
        b.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(50).IsRequired();
        b.HasIndex(x => x.Nombre).IsUnique();
        b.Property(x => x.EsSistema).HasColumnName("es_sistema");

        // Seed con Ids FIJOS (Unidad 4, punto 7.3): si cambiaran en cada lectura, EF
        // generaría migraciones innecesarias. Los nombres salen de Constants/NombresRol.
        b.HasData(
            new { Id = 1, Nombre = NombresRol.Productor, EsSistema = true },
            new { Id = 2, Nombre = NombresRol.IngenieroAgronomo, EsSistema = true },
            new { Id = 3, Nombre = NombresRol.Administrador, EsSistema = true },
            new { Id = 4, Nombre = NombresRol.SuperAdministrador, EsSistema = true });
    }
}
