using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

/// <summary>
/// Adaptador: implementa el puerto del dominio con EF Core.
/// Solo accede a datos; las reglas de negocio viven en el dominio.
/// AsNoTracking en las lecturas: no se modifican, así que EF no necesita rastrearlas.
/// </summary>
public class TipoCultivoRepositorio(SaaDbContext context) : ITipoCultivoRepositorio
{
    public Task<TipoCultivo?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        context.TiposCultivo.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<TipoCultivo>> ListarAsync(CancellationToken ct = default) =>
        await context.TiposCultivo.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync(ct);
}
