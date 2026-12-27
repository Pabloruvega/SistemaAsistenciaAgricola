using SAA.Domain.ValueObjects;

namespace SAA.Application.Contracts.Infrastructure;

/// <summary>
/// Puerto hacia el pronóstico del tiempo (RF12, RNF20). La implementación consulta Open-Meteo y,
/// si no responde, OpenWeatherMap. Si ninguno responde, lanza ServicioExternoNoDisponibleException.
/// </summary>
public interface IServicioPronostico
{
    /// <summary>Mínima y máxima diarias (aire a 2 m, °C) desde hoy, en la zona horaria del punto.</summary>
    Task<PronosticoObtenido> ObtenerPronosticoAsync(Coordenada punto, int dias, CancellationToken ct = default);
}

/// <summary>El pronóstico y el proveedor que lo dio (para la auditoría y para citar la fuente).</summary>
public sealed record PronosticoObtenido(string Proveedor, IReadOnlyList<PronosticoDiario> Dias);
