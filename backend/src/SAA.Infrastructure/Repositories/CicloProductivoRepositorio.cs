using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

/// <summary>Adaptador EF Core de ciclos. Siempre incluye la Configuracion (parte del agregado).</summary>
public class CicloProductivoRepositorio(SaaDbContext context) : ICicloProductivoRepositorio
{
    public Task<CicloProductivo?> ObtenerActivoDeLoteAsync(int loteId, CancellationToken ct = default) =>
        context.CiclosProductivos
            .Include(c => c.Configuracion)
            .FirstOrDefaultAsync(c => c.LoteId == loteId && c.Estado != EstadoCiclo.Cosechado, ct);

    public async Task<IReadOnlyList<CicloProductivo>> ListarEnCursoAsync(CancellationToken ct = default) =>
        await context.CiclosProductivos
            .Include(c => c.Configuracion)
            .Where(c => c.Estado == EstadoCiclo.EnCurso
                        && context.Lotes.Any(l => l.Id == c.LoteId && l.EstaActivo))
            .OrderBy(c => c.LoteId)
            .ToListAsync(ct);

    public async Task AgregarAsync(CicloProductivo ciclo, CancellationToken ct = default) =>
        await context.CiclosProductivos.AddAsync(ciclo, ct);
}
