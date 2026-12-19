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
}
