using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

public class AlertaClimaticaRepositorio(SaaDbContext context) : IAlertaClimaticaRepositorio
{
    public Task<bool> ExisteAsync(int cicloId, TipoEventoClimatico evento, DateOnly fechaEvento, CancellationToken ct = default) =>
        context.AlertasClimaticas.AnyAsync(a => a.CicloId == cicloId && a.Evento == evento && a.FechaEvento == fechaEvento, ct);

    public async Task<IReadOnlyList<AlertaClimatica>> ListarDeLoteAsync(int loteId, int limite, CancellationToken ct = default) =>
        await context.AlertasClimaticas.AsNoTracking()
            .Where(a => a.LoteId == loteId)
            .OrderByDescending(a => a.DetectadaEn)
            .Take(limite)
            .ToListAsync(ct);

    public async Task AgregarAsync(AlertaClimatica alerta, CancellationToken ct = default) =>
        await context.AlertasClimaticas.AddAsync(alerta, ct);
}
