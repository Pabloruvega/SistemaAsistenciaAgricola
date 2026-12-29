using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

public class AplicacionRepositorio(SaaDbContext context) : IAplicacionRepositorio
{
    public async Task<IReadOnlyList<Aplicacion>> ListarDeCicloAsync(int cicloId, CancellationToken ct = default) =>
        await context.Aplicaciones.AsNoTracking()
            .Where(a => a.CicloId == cicloId)
            .OrderByDescending(a => a.FechaAplicacion).ThenByDescending(a => a.Id)
            .ToListAsync(ct);

    public async Task AgregarAsync(Aplicacion aplicacion, CancellationToken ct = default) =>
        await context.Aplicaciones.AddAsync(aplicacion, ct);
}
