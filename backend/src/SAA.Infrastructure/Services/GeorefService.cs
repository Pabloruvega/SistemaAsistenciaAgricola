using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;

namespace SAA.Infrastructure.Services;

/// <summary>
/// Adaptador de Georef (apis.datos.gob.ar/georef). Es un "typed HttpClient": ASP.NET Core le inyecta
/// un HttpClient ya configurado con la URL base y el tiempo de espera (InfrastructureServiceExtensions).
///
/// C08: si Georef no responde, tarda demasiado o devuelve algo inesperado, se lanza
/// ServicioExternoNoDisponibleException (→ 503) y el usuario completa los datos a mano.
/// </summary>
public sealed class GeorefService(HttpClient http, ILogger<GeorefService> logger) : IGeorefService
{
    private const string MensajeNoDisponible =
        "El servicio Georef no está disponible en este momento. Podés completar la ubicación a mano.";

    public async Task<UbicacionGeoref> ObtenerUbicacionAsync(double latitud, double longitud, CancellationToken ct = default)
    {
        var url = string.Create(CultureInfo.InvariantCulture, $"ubicacion?lat={latitud}&lon={longitud}");
        var respuesta = await ObtenerAsync<RespuestaUbicacion>(url, ct);
        var u = respuesta.Ubicacion;
        return new UbicacionGeoref(AEntidad(u?.Provincia), AEntidad(u?.Departamento), AEntidad(u?.Municipio));
    }

    public async Task<IReadOnlyList<EntidadGeoref>> ListarLocalidadesAsync(string departamentoId, CancellationToken ct = default)
    {
        var url = $"localidades?departamento={Uri.EscapeDataString(departamentoId)}&campos=id,nombre&max=1000";
        var respuesta = await ObtenerAsync<RespuestaLocalidades>(url, ct);
        return (respuesta.Localidades ?? [])
            .Select(AEntidad)
            .OfType<EntidadGeoref>()
            .OrderBy(l => l.Nombre, StringComparer.Create(new CultureInfo("es-AR"), ignoreCase: true))
            .ToList();
    }

    private async Task<T> ObtenerAsync<T>(string url, CancellationToken ct)
    {
        try
        {
            using var respuesta = await http.GetAsync(url, ct);
            if (!respuesta.IsSuccessStatusCode)
            {
                logger.LogWarning("Georef respondió {Estado} para {Url}", (int)respuesta.StatusCode, url);
                throw new ServicioExternoNoDisponibleException(MensajeNoDisponible);
            }
            return await respuesta.Content.ReadFromJsonAsync<T>(ct)
                ?? throw new ServicioExternoNoDisponibleException(MensajeNoDisponible);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException
                                   || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            // TaskCanceledException sin cancelación del usuario = se agotó el tiempo de espera
            logger.LogWarning(ex, "No se pudo consultar Georef ({Url})", url);
            throw new ServicioExternoNoDisponibleException(MensajeNoDisponible);
        }
    }

    private static EntidadGeoref? AEntidad(EntidadJson? e) =>
        string.IsNullOrWhiteSpace(e?.Id) || string.IsNullOrWhiteSpace(e.Nombre) ? null : new EntidadGeoref(e.Id, e.Nombre);

    // Forma de las respuestas JSON de Georef (solo los campos que se usan)
    private sealed record EntidadJson(string? Id, string? Nombre);
    private sealed record UbicacionJson(EntidadJson? Provincia, EntidadJson? Departamento, EntidadJson? Municipio);
    private sealed record RespuestaUbicacion(UbicacionJson? Ubicacion);
    private sealed record RespuestaLocalidades(List<EntidadJson>? Localidades);
}
