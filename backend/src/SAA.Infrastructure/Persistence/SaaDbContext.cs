using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;

namespace SAA.Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core. Vive en Infrastructure: el dominio no lo conoce.
/// Implementa IUnitOfWork: SaveChangesAsync confirma en una transacción todo lo que
/// hizo un caso de uso. Cada fase agrega sus DbSet (Lote en la fase 2, etc.).
/// </summary>
public class SaaDbContext(DbContextOptions<SaaDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<TipoCultivo> TiposCultivo => Set<TipoCultivo>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<TokenUsuario> TokensUsuario => Set<TokenUsuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Habilita PostGIS para las geometrías de lote (fase 2).
        modelBuilder.HasPostgresExtension("postgis");

        // Aplica todas las clases IEntityTypeConfiguration<T> de Persistence/Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SaaDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
