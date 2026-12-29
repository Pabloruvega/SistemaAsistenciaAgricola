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
    public DbSet<VariedadCultivo> VariedadesCultivo => Set<VariedadCultivo>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<TokenUsuario> TokensUsuario => Set<TokenUsuario>();
    public DbSet<RegistroAuditoria> RegistrosAuditoria => Set<RegistroAuditoria>();
    public DbSet<Lote> Lotes => Set<Lote>();
    public DbSet<AccesoLote> AccesosLote => Set<AccesoLote>();
    public DbSet<CicloProductivo> CiclosProductivos => Set<CicloProductivo>();
    public DbSet<ConfiguracionCultivo> ConfiguracionesCultivo => Set<ConfiguracionCultivo>();
    public DbSet<AlertaClimatica> AlertasClimaticas => Set<AlertaClimatica>();
    public DbSet<PreferenciaAlerta> PreferenciasAlerta => Set<PreferenciaAlerta>();
    public DbSet<ProductoCatalogo> ProductosCatalogo => Set<ProductoCatalogo>();
    public DbSet<Aplicacion> Aplicaciones => Set<Aplicacion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Habilita PostGIS para las geometrías de lote (fase 2).
        modelBuilder.HasPostgresExtension("postgis");

        // BaseEntity es solo una clase base de C# (aporta el Id), no una tabla. Hay que aclararlo
        // ANTES de las configuraciones: RegistroAuditoria tiene una referencia de tipo BaseEntity
        // (EntidadPendiente) y, sin esto, EF la toma como entidad y como base de las demás.
        modelBuilder.Ignore<BaseEntity>();

        // Aplica todas las clases IEntityTypeConfiguration<T> de Persistence/Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SaaDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    /// <summary>
    /// Guarda todo en una transacción. Caso especial de la bitácora: un registro sobre una entidad
    /// que se crea en el mismo caso de uso (por ejemplo, "usuario registrado") necesita el Id que la
    /// base le asigna a esa entidad. Entonces, dentro de UNA transacción:
    ///   1. se guarda todo lo demás (la base asigna los Id),
    ///   2. se completa entity_id en esos registros y se guardan.
    /// Si algo falla, no queda nada guardado (ni la entidad ni su registro).
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var pendientes = ChangeTracker.Entries<RegistroAuditoria>()
            .Where(e => e.State == EntityState.Added && e.Entity.EntidadPendiente is not null)
            .Select(e => e.Entity)
            .ToList();

        if (pendientes.Count == 0)
            return await base.SaveChangesAsync(cancellationToken);

        // Si ya hay una transacción abierta se usa esa; si no, se abre una propia
        await using var transaccion = Database.CurrentTransaction is null
            ? await Database.BeginTransactionAsync(cancellationToken)
            : null;

        foreach (var registro in pendientes)
            Entry(registro).State = EntityState.Detached;

        var filas = await base.SaveChangesAsync(cancellationToken);

        foreach (var registro in pendientes)
        {
            registro.ResolverEntidadPendiente();
            RegistrosAuditoria.Add(registro);
        }

        filas += await base.SaveChangesAsync(cancellationToken);

        if (transaccion is not null)
            await transaccion.CommitAsync(cancellationToken);

        return filas;
    }
}
