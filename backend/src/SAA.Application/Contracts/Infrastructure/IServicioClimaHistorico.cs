using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Contracts.Infrastructure;

/// <summary>
/// Puerto de las temperaturas pasadas de un punto (RF16): lo implementa Infrastructure con la API histórica
/// de Open-Meteo. Si no responde, lanza ServicioExternoNoDisponibleException y la estimación de cosecha
/// se calcula solo con el ciclo del cultivo (HU-16).
/// Los días que el proveedor todavía no tiene (los últimos, por la demora de los datos) no vienen en la lista.
/// </summary>
public interface IServicioClimaHistorico
{
    /// <summary>Media diaria = (mínima + máxima) / 2, en °C, desde y hasta inclusive.</summary>
    Task<IReadOnlyList<TemperaturaMediaDiaria>> ObtenerTemperaturasMediasAsync(
        Coordenada punto, DateOnly desde, DateOnly hasta, CancellationToken ct = default);
}
