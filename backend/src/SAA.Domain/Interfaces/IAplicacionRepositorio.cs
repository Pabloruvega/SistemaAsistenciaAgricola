using SAA.Domain.Entities;

namespace SAA.Domain.Interfaces;

/// <summary>Puerto de persistencia de las aplicaciones (RF15).</summary>
public interface IAplicacionRepositorio
{
    /// <summary>Las del ciclo, de la más reciente a la más antigua.</summary>
    Task<IReadOnlyList<Aplicacion>> ListarDeCicloAsync(int cicloId, CancellationToken ct = default);

    Task AgregarAsync(Aplicacion aplicacion, CancellationToken ct = default);
}
