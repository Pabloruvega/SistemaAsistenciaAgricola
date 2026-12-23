using SAA.Domain.Entities;

namespace SAA.Domain.Interfaces;

/// <summary>Puerto de persistencia de lotes. Siempre devuelve el lote con sus Accesos cargados.</summary>
public interface ILoteRepositorio
{
    /// <summary>Lote activo por Id, o null si no existe o fue eliminado.</summary>
    Task<Lote?> ObtenerActivoPorIdAsync(int id, CancellationToken ct = default);

    /// <summary>RF08: lotes activos a los que el usuario tiene un acceso vigente, ordenados por nombre.</summary>
    Task<IReadOnlyList<Lote>> ListarActivosDeUsuarioAsync(int usuarioId, CancellationToken ct = default);

    /// <summary>Todos los lotes activos (Administrador y Super Administrador), ordenados por nombre.</summary>
    Task<IReadOnlyList<Lote>> ListarActivosAsync(CancellationToken ct = default);

    Task AgregarAsync(Lote lote, CancellationToken ct = default);
}
