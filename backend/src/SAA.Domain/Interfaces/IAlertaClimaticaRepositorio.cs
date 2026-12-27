using SAA.Domain.Entities;
using SAA.Domain.Enums;

namespace SAA.Domain.Interfaces;

/// <summary>Puerto de persistencia de alertas climáticas.</summary>
public interface IAlertaClimaticaRepositorio
{
    /// <summary>Indica si ya hay una alerta de ese evento para ese día en el ciclo (evita repetir el aviso).</summary>
    Task<bool> ExisteAsync(int cicloId, TipoEventoClimatico evento, DateOnly fechaEvento, CancellationToken ct = default);

    /// <summary>Últimas alertas del lote, de la más reciente a la más antigua.</summary>
    Task<IReadOnlyList<AlertaClimatica>> ListarDeLoteAsync(int loteId, int limite, CancellationToken ct = default);

    Task AgregarAsync(AlertaClimatica alerta, CancellationToken ct = default);
}
