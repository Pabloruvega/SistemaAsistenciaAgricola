using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Tabla acceso_lote (Ilustración 6 del TFT). Diferencia con el diagrama: los Id son int.
/// access_level usa el enum nativo de PostgreSQL (MapEnum en InfrastructureServiceExtensions).
/// </summary>
public class AccesoLoteConfiguration : IEntityTypeConfiguration<AccesoLote>
{
    public void Configure(EntityTypeBuilder<AccesoLote> b)
    {
        b.ToTable("acceso_lote");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_access_lot");

        b.Property(x => x.UsuarioId).HasColumnName("user_id").IsRequired();
        b.HasOne(x => x.Usuario).WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Property(x => x.LoteId).HasColumnName("lot_id").IsRequired();

        b.Property(x => x.Nivel).HasColumnName("access_level").IsRequired();
        b.Property(x => x.OtorgadoEn).HasColumnName("granted_at").IsRequired();

        // Auto-FK sobre usuario: quién otorgó el acceso
        b.Property(x => x.OtorgadoPorId).HasColumnName("granted_by").IsRequired();
        b.HasOne<Usuario>().WithMany()
            .HasForeignKey(x => x.OtorgadoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Property(x => x.RevocadoEn).HasColumnName("revoked_at");

        // Un usuario no puede tener dos accesos VIGENTES al mismo lote (sí puede tener revocados)
        b.HasIndex(x => new { x.UsuarioId, x.LoteId })
            .IsUnique()
            .HasFilter("revoked_at IS NULL");
    }
}
