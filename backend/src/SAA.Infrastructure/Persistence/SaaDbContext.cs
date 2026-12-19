using Microsoft.EntityFrameworkCore;
using SAA.Domain.Cultivos;

namespace SAA.Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core. Vive en Infraestructura: el dominio no lo conoce.
/// Cada fase agrega sus DbSet (Usuario y Rol en la fase 1, Lote en la fase 2, etc.).
/// </summary>
public class SaaDbContext(DbContextOptions<SaaDbContext> options) : DbContext(options)
{
    public DbSet<TipoCultivo> TiposCultivo => Set<TipoCultivo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Habilita PostGIS para las geometrías de lote (fase 2).
        modelBuilder.HasPostgresExtension("postgis");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SaaDbContext).Assembly);
    }
}
