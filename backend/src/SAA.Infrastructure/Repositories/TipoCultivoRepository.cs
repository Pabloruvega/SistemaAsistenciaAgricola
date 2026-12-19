using Microsoft.EntityFrameworkCore;
using SAA.Domain.Cultivos;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

/// <summary>Adaptador: implementa el puerto del dominio usando EF Core.</summary>
public class TipoCultivoRepository(SaaDbContext db) : ITipoCultivoRepository
{
    public Task<TipoCultivo?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        db.TiposCultivo.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<TipoCultivo>> ListarAsync(CancellationToken ct = default) =>
        await db.TiposCultivo.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync(ct);
}
