namespace SAA.Domain.Cultivos;

/// <summary>
/// Puerto (contrato) definido en el dominio. Lo implementa la capa de Infraestructura con EF Core.
/// El dominio no sabe que existe una base de datos.
/// </summary>
public interface ITipoCultivoRepository
{
    Task<TipoCultivo?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<TipoCultivo>> ListarAsync(CancellationToken ct = default);
}
