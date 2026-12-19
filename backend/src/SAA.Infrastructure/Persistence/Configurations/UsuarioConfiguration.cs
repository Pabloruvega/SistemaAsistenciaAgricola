using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAA.Domain.Entities;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de Usuario a la tabla usuario.</summary>
public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> b)
    {
        b.ToTable("usuario", t =>
            t.HasCheckConstraint("ck_usuario_intentos_fallidos", "intentos_fallidos >= 0"));

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_user");

        b.Property(x => x.NombreCompleto).HasColumnName("nombre_completo")
            .HasMaxLength(Usuario.LongitudMaximaNombre).IsRequired();

        // Value Object Email como "tipo propio": se guarda en la columna email de la misma tabla.
        // Así las búsquedas (u.Email.Value == ...) se traducen a SQL y el índice único evita
        // correos duplicados también a nivel de base de datos (RF01).
        b.OwnsOne(x => x.Email, email =>
        {
            email.Property(e => e.Value).HasColumnName("email")
                .HasMaxLength(Email.LongitudMaxima).IsRequired();
            email.HasIndex(e => e.Value).IsUnique();
        });
        b.Navigation(x => x.Email).IsRequired();

        // Hash BCrypt (60 caracteres); nunca la contraseña en texto plano (RNF07)
        b.Property(x => x.HashContrasena).HasColumnName("hash_contrasena").HasMaxLength(100).IsRequired();

        b.Property(x => x.RolId).HasColumnName("rol_id");
        b.HasOne(x => x.Rol).WithMany()
            .HasForeignKey(x => x.RolId)
            .OnDelete(DeleteBehavior.Restrict); // no se puede borrar un rol con usuarios

        b.Property(x => x.EmailConfirmado).HasColumnName("email_confirmado");
        b.Property(x => x.IntentosFallidos).HasColumnName("intentos_fallidos");
        b.Property(x => x.BloqueadoHasta).HasColumnName("bloqueado_hasta");
        b.Property(x => x.FechaAlta).HasColumnName("fecha_alta");
    }
}
