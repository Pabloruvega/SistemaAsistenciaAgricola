using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Services.Clima;

/// <summary>
/// Adaptador de la API histórica de Open-Meteo (archive-api, endpoint v1/archive) para RF16.
/// Pide temperature_2m_min y temperature_2m_max (la documentación no confirma temperature_2m_mean) y
/// calcula la media diaria. Los datos ERA5 llegan con unos 5 días de demora: esos días vienen vacíos y se omiten.
/// Cada respuesta se guarda 12 horas en memoria: los datos pasados no cambian y así la pantalla del ciclo no
/// consulta la API cada vez que se abre. Licencia CC BY 4.0 (citar a Open-Meteo).
/// </summary>
public sealed class OpenMeteoHistorico(HttpClient http, IMemoryCache cache, ILogger<OpenMeteoHistorico> logger) : IServicioClimaHistorico
{
    private static readonly TimeSpan Vigencia = TimeSpan.FromHours(12);

    public async Task<IReadOnlyList<TemperaturaMediaDiaria>> ObtenerTemperaturasMediasAsync(
        Coordenada punto, DateOnly desde, DateOnly hasta, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(punto);
        if (hasta < desde) return [];

        var url = string.Create(CultureInfo.InvariantCulture,
            $"v1/archive?latitude={punto.Latitud}&longitude={punto.Longitud}" +
            $"&start_date={desde:yyyy-MM-dd}&end_date={hasta:yyyy-MM-dd}" +
            $"&daily=temperature_2m_min,temperature_2m_max&timezone=auto");
        if (cache.TryGetValue(url, out IReadOnlyList<TemperaturaMediaDiaria>? guardado) && guardado is not null)
            return guardado;

        try
        {
            using var respuesta = await http.GetAsync(url, ct);
            if (!respuesta.IsSuccessStatusCode)
                throw new ProveedorPronosticoException($"La API histórica de Open-Meteo respondió {(int)respuesta.StatusCode}.");
            var cuerpo = await respuesta.Content.ReadFromJsonAsync<OpenMeteoProveedor.Respuesta>(ct)
                ?? throw new ProveedorPronosticoException("La API histórica de Open-Meteo devolvió una respuesta vacía.");

            IReadOnlyList<TemperaturaMediaDiaria> medias = OpenMeteoProveedor.Convertir(cuerpo)
                .Select(d => new TemperaturaMediaDiaria(d.Fecha, Math.Round((d.MinimaC + d.MaximaC) / 2m, 1)))
                .ToList();
            cache.Set(url, medias, Vigencia);
            return medias;
        }
        catch (Exception ex) when (ex is ProveedorPronosticoException or HttpRequestException or JsonException
                                   || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            logger.LogWarning(ex, "No se pudo consultar la API histórica de Open-Meteo para {Punto}", punto);
            throw new ServicioExternoNoDisponibleException("No se pudieron obtener las temperaturas pasadas.");
        }
    }
}
