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

    public async Task<IReadOnlyList<VariedadCultivo>> ListarVariedadesAsync(
        IReadOnlyCollection<int>? tiposCultivoIds = null, CancellationToken ct = default)
    {
        var consulta = context.VariedadesCultivo.AsNoTracking().Where(v => v.Activo);
        if (tiposCultivoIds is not null)
            consulta = consulta.Where(v => tiposCultivoIds.Contains(v.TipoCultivoId));
        return await consulta.OrderBy(v => v.Nombre).ToListAsync(ct);
    }

    public Task<VariedadCultivo?> ObtenerVariedadPorIdAsync(int id, CancellationToken ct = default) =>
        context.VariedadesCultivo.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id, ct);
}
