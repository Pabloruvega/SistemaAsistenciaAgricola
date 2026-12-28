using SAA.Domain.Entities;
using SAA.Domain.Interfaces;

namespace SAA.Application.Tests.Clima;

/// <summary>Repositorio de preferencias en memoria (compartido por las pruebas de clima).</summary>
internal sealed class PreferenciasFake : IPreferenciaAlertaRepositorio
{
    public List<PreferenciaAlerta> Guardadas { get; } = [];

    public Task<IReadOnlyList<PreferenciaAlerta>> ListarDeUsuarioAsync(int usuarioId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<PreferenciaAlerta>>(Guardadas.Where(p => p.UsuarioId == usuarioId).ToList());

    public Task<IReadOnlyList<PreferenciaAlerta>> ListarDeUsuariosAsync(IReadOnlyCollection<int> usuariosIds, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<PreferenciaAlerta>>(Guardadas.Where(p => usuariosIds.Contains(p.UsuarioId)).ToList());

    public Task AgregarAsync(PreferenciaAlerta preferencia, CancellationToken ct = default)
    {
        Guardadas.Add(preferencia);
        return Task.CompletedTask;
    }
}
