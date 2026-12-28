using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

public class PreferenciaAlertaRepositorio(SaaDbContext context) : IPreferenciaAlertaRepositorio
{
    public async Task<IReadOnlyList<PreferenciaAlerta>> ListarDeUsuarioAsync(int usuarioId, CancellationToken ct = default) =>
        await context.PreferenciasAlerta.Where(p => p.UsuarioId == usuarioId).ToListAsync(ct);

    public async Task<IReadOnlyList<PreferenciaAlerta>> ListarDeUsuariosAsync(IReadOnlyCollection<int> usuariosIds, CancellationToken ct = default) =>
        await context.PreferenciasAlerta.AsNoTracking().Where(p => usuariosIds.Contains(p.UsuarioId)).ToListAsync(ct);

    public async Task AgregarAsync(PreferenciaAlerta preferencia, CancellationToken ct = default) =>
        await context.PreferenciasAlerta.AddAsync(preferencia, ct);
}
