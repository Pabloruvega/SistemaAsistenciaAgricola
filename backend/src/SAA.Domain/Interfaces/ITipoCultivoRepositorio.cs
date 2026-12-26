using SAA.Domain.Entities;

namespace SAA.Domain.Interfaces;

/// <summary>
/// Puerto (contrato) del catálogo de cultivos. Define QUÉ necesita el sistema;
/// Infrastructure define CÓMO (EF Core). El dominio no sabe que existe una base de datos.
/// </summary>
public interface ITipoCultivoRepositorio
{
    Task<TipoCultivo?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<TipoCultivo>> ListarAsync(CancellationToken ct = default);

    /// <summary>Variedades activas de los cultivos indicados (todas si la lista es nula), ordenadas por nombre.</summary>
    Task<IReadOnlyList<VariedadCultivo>> ListarVariedadesAsync(IReadOnlyCollection<int>? tiposCultivoIds = null, CancellationToken ct = default);

    Task<VariedadCultivo?> ObtenerVariedadPorIdAsync(int id, CancellationToken ct = default);
}
