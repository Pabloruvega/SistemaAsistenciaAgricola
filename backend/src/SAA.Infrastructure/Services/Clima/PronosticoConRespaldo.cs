using Microsoft.Extensions.Logging;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Services.Clima;

/// <summary>
/// Implementación del puerto IServicioPronostico (RNF20): prueba los proveedores en orden
/// (Open-Meteo, luego OpenWeatherMap si tiene clave) y devuelve el primero que responde.
/// Si ninguno responde, lanza ServicioExternoNoDisponibleException; el monitoreo lo registra y
/// reintenta en la próxima vuelta (RNF21: el resto del sistema sigue funcionando).
/// </summary>
public sealed class PronosticoConRespaldo(
    IEnumerable<IProveedorPronostico> proveedores,
    ILogger<PronosticoConRespaldo> logger) : IServicioPronostico
{
    public const int MaximoDias = 5; // lo que cubre OpenWeatherMap gratis; Open-Meteo llega a 16

    public async Task<PronosticoObtenido> ObtenerPronosticoAsync(Coordenada punto, int dias, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(punto);
        if (dias is < 1 or > MaximoDias)
            throw new ArgumentOutOfRangeException(nameof(dias), $"Entre 1 y {MaximoDias} días.");

        foreach (var proveedor in proveedores)
        {
            try
            {
                var resultado = await proveedor.ObtenerAsync(punto, dias, ct);
                if (resultado.Count > 0) return new PronosticoObtenido(proveedor.Nombre, resultado);
                logger.LogWarning("{Proveedor} no devolvió días de pronóstico para {Punto}", proveedor.Nombre, punto);
            }
            catch (ProveedorPronosticoException ex)
            {
                logger.LogWarning(ex, "Falló {Proveedor} para {Punto}; se prueba el siguiente", proveedor.Nombre, punto);
            }
        }
        throw new ServicioExternoNoDisponibleException("No hay servicio de pronóstico disponible en este momento.");
    }
}
