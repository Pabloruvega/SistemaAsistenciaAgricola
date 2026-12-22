using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de TokenUsuario a la tabla token_usuario (enlaces de activación y recuperación).</summary>
public class TokenUsuarioConfiguration : IEntityTypeConfiguration<TokenUsuario>
{
    public void Configure(EntityTypeBuilder<TokenUsuario> b)
    {
        b.ToTable("token_usuario");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_token");

        b.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        b.HasOne(x => x.Usuario).WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade); // los tokens no tienen sentido sin su usuario

        b.Property(x => x.Tipo).HasColumnName("tipo").HasConversion<string>().HasMaxLength(30);

        // SHA-256 en hexadecimal: siempre 64 caracteres. Único: se busca el enlace por su hash.
        b.Property(x => x.HashToken).HasColumnName("hash_token").HasMaxLength(64).IsFixedLength().IsRequired();
        b.HasIndex(x => x.HashToken).IsUnique();

        b.Property(x => x.CreadoEn).HasColumnName("creado_en");
        b.Property(x => x.ExpiraEn).HasColumnName("expira_en");
        b.Property(x => x.UsadoEn).HasColumnName("usado_en");

        // Para invalidar rápido los enlaces pendientes de un usuario
        b.HasIndex(x => new { x.UsuarioId, x.Tipo });

        b.Ignore(x => x.FueUsado);
    }
}
