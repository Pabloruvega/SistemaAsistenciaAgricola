using SAA.Domain.Entities;

namespace SAA.Domain.Interfaces;

public interface IPreferenciaAlertaRepositorio
{
    /// <summary>Preferencias guardadas de un usuario (con seguimiento de cambios, para poder editarlas).</summary>
    Task<IReadOnlyList<PreferenciaAlerta>> ListarDeUsuarioAsync(int usuarioId, CancellationToken ct = default);

    /// <summary>Preferencias guardadas de varios usuarios (las usa el monitoreo para filtrar los avisos).</summary>
    Task<IReadOnlyList<PreferenciaAlerta>> ListarDeUsuariosAsync(IReadOnlyCollection<int> usuariosIds, CancellationToken ct = default);

    Task AgregarAsync(PreferenciaAlerta preferencia, CancellationToken ct = default);
}
