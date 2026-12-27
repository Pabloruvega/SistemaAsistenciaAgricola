using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Services.Clima;

/// <summary>
/// Adaptador de Open-Meteo (proveedor principal). Typed HttpClient: la URL base y el tiempo de espera
/// los configura InfrastructureServiceExtensions.
/// Pide mínima y máxima diarias, lluvia acumulada (precipitation_sum, mm) y ráfaga máxima
/// (wind_gusts_10m_max, km/h) con timezone=auto, así cada día es el día local del lote. Datos bajo licencia CC BY 4.0: hay que citar a Open-Meteo donde se muestren.
/// </summary>
public sealed class OpenMeteoProveedor(HttpClient http) : IProveedorPronostico
{
    public string Nombre => "Open-Meteo";

    public async Task<IReadOnlyList<PronosticoDiario>> ObtenerAsync(Coordenada punto, int dias, CancellationToken ct)
    {
        var url = string.Create(CultureInfo.InvariantCulture,
            $"v1/forecast?latitude={punto.Latitud}&longitude={punto.Longitud}" +
            $"&daily=temperature_2m_min,temperature_2m_max,precipitation_sum,wind_gusts_10m_max&timezone=auto&forecast_days={dias}");
        try
        {
            using var respuesta = await http.GetAsync(url, ct);
            if (!respuesta.IsSuccessStatusCode)
                throw new ProveedorPronosticoException($"Open-Meteo respondió {(int)respuesta.StatusCode}.");
            var cuerpo = await respuesta.Content.ReadFromJsonAsync<Respuesta>(ct)
                ?? throw new ProveedorPronosticoException("Open-Meteo devolvió una respuesta vacía.");
            return Convertir(cuerpo);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException
                                   || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            throw new ProveedorPronosticoException("No se pudo consultar Open-Meteo.", ex);
        }
    }

    /// <summary>Arma los días; un día sin mínima o máxima se omite. Lluvia y ráfaga pueden faltar (quedan nulas).</summary>
    internal static IReadOnlyList<PronosticoDiario> Convertir(Respuesta r)
    {
        var d = r.Daily ?? throw new ProveedorPronosticoException("Open-Meteo no devolvió el bloque daily.");
        if (d.Time is null || d.Min is null || d.Max is null || d.Min.Count != d.Time.Count || d.Max.Count != d.Time.Count)
            throw new ProveedorPronosticoException("Open-Meteo devolvió datos diarios incompletos.");

        var resultado = new List<PronosticoDiario>();
        for (var i = 0; i < d.Time.Count; i++)
        {
            if (d.Min[i] is not { } min || d.Max[i] is not { } max) continue;
            if (!DateOnly.TryParseExact(d.Time[i], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
                throw new ProveedorPronosticoException($"Open-Meteo devolvió una fecha inválida: {d.Time[i]}.");
            resultado.Add(new PronosticoDiario(fecha, Math.Round(min, 1), Math.Round(max, 1),
                Valor(d.Lluvia, i), Valor(d.Rafaga, i)));
        }
        return resultado;
    }

    private static decimal? Valor(List<decimal?>? lista, int i) =>
        lista is not null && i < lista.Count && lista[i] is { } v ? Math.Round(Math.Max(v, 0), 1) : null;

    // Forma de la respuesta JSON (solo los campos que se usan)
    internal sealed record Respuesta([property: JsonPropertyName("daily")] Diario? Daily);
    internal sealed record Diario(
        [property: JsonPropertyName("time")] List<string>? Time,
        [property: JsonPropertyName("temperature_2m_min")] List<decimal?>? Min,
        [property: JsonPropertyName("temperature_2m_max")] List<decimal?>? Max,
        [property: JsonPropertyName("precipitation_sum")] List<decimal?>? Lluvia = null,
        [property: JsonPropertyName("wind_gusts_10m_max")] List<decimal?>? Rafaga = null);
}
