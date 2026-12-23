using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

/// <summary>Adaptador EF Core de lotes. Siempre incluye los Accesos (los necesita la política de permisos).</summary>
public class LoteRepositorio(SaaDbContext context) : ILoteRepositorio
{
    private IQueryable<Lote> Activos => context.Lotes.Include(l => l.Accesos).Where(l => l.EstaActivo);

    public async Task<Lote?> ObtenerActivoPorIdAsync(int id, CancellationToken ct = default) =>
        await Activos.FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<Lote>> ListarActivosDeUsuarioAsync(int usuarioId, CancellationToken ct = default) =>
        await Activos
            .Where(l => l.Accesos.Any(a => a.UsuarioId == usuarioId && a.RevocadoEn == null))
            .OrderBy(l => l.Nombre)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Lote>> ListarActivosAsync(CancellationToken ct = default) =>
        await Activos.OrderBy(l => l.Nombre).AsNoTracking().ToListAsync(ct);

    public async Task AgregarAsync(Lote lote, CancellationToken ct = default) =>
        await context.Lotes.AddAsync(lote, ct);
}
