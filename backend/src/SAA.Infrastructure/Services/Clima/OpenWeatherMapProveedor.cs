using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Services.Clima;

/// <summary>
/// Adaptador de OpenWeatherMap (respaldo, RNF20). Usa el pronóstico de 5 días con pasos de 3 horas
/// (data/2.5/forecast). Ese servicio no da mínima y máxima diarias: se agrupan los pasos por día local
/// (dt + city.timezone) y se toma la menor y la mayor temperatura, la suma de lluvia y nieve
/// (rain.3h + snow.3h, mm) y la mayor ráfaga (wind.gust, que con units=metric viene en m/s → km/h).
/// Un campo de lluvia o nieve que falta significa que no se pronostica ese fenómeno (0 mm).
///
/// Limitación: con pasos de 3 horas la mínima real puede quedar entre dos pasos, así que la estimación
/// de helada es menos precisa que la de Open-Meteo. Por eso es el respaldo y no el principal.
/// </summary>
public sealed class OpenWeatherMapProveedor(HttpClient http, IOptions<OpenWeatherMapOptions> opciones) : IProveedorPronostico
{
    /// <summary>Un día con menos pasos que esto (el último, cortado) no se usa: su mínima o máxima no sería confiable.</summary>
    private const int PasosDiaCompleto = 8;
    private const decimal MetrosPorSegundoAKmh = 3.6m;

    public string Nombre => "OpenWeatherMap";

    public async Task<IReadOnlyList<PronosticoDiario>> ObtenerAsync(Coordenada punto, int dias, CancellationToken ct)
    {
        var clave = opciones.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(clave))
            throw new ProveedorPronosticoException("OpenWeatherMap no está configurado (falta la clave).");

        var url = string.Create(CultureInfo.InvariantCulture,
            $"data/2.5/forecast?lat={punto.Latitud}&lon={punto.Longitud}&units=metric&appid={Uri.EscapeDataString(clave)}");
        try
        {
            using var respuesta = await http.GetAsync(url, ct);
            if (!respuesta.IsSuccessStatusCode)
                // Sin la URL en el mensaje: lleva la clave
                throw new ProveedorPronosticoException($"OpenWeatherMap respondió {(int)respuesta.StatusCode}.");
            var cuerpo = await respuesta.Content.ReadFromJsonAsync<Respuesta>(ct)
                ?? throw new ProveedorPronosticoException("OpenWeatherMap devolvió una respuesta vacía.");
            return Agrupar(cuerpo, dias);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException
                                   || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            throw new ProveedorPronosticoException("No se pudo consultar OpenWeatherMap.", ex);
        }
    }

    internal static IReadOnlyList<PronosticoDiario> Agrupar(Respuesta r, int dias)
    {
        if (r.List is null || r.List.Count == 0)
            throw new ProveedorPronosticoException("OpenWeatherMap no devolvió pasos de pronóstico.");
        var desfase = TimeSpan.FromSeconds(r.City?.Timezone ?? 0);

        var porDia = r.List
            .Where(p => p.Main is not null)
            .GroupBy(p => DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeSeconds(p.Dt).ToOffset(desfase).DateTime))
            .OrderBy(g => g.Key)
            .ToList();

        var resultado = new List<PronosticoDiario>();
        for (var i = 0; i < porDia.Count && resultado.Count < dias; i++)
        {
            var g = porDia[i];
            // El primer día (hoy) llega parcial y se usa igual; un día cortado al final, no
            if (i > 0 && g.Count() < PasosDiaCompleto) continue;
            var min = g.Min(p => p.Main!.TempMin ?? p.Main.Temp);
            var max = g.Max(p => p.Main!.TempMax ?? p.Main.Temp);
            var lluvia = g.Sum(p => (p.Rain?.TresHoras ?? 0) + (p.Snow?.TresHoras ?? 0));
            var rafagas = g.Where(p => p.Wind?.Gust is not null).Select(p => p.Wind!.Gust!.Value).ToList();
            decimal? rafagaKmh = rafagas.Count > 0 ? Math.Round(rafagas.Max() * MetrosPorSegundoAKmh, 1) : null;
            resultado.Add(new PronosticoDiario(g.Key, Math.Round(min, 1), Math.Round(max, 1), Math.Round(lluvia, 1), rafagaKmh));
        }
        return resultado;
    }

    internal sealed record Respuesta(
        [property: JsonPropertyName("list")] List<Paso>? List,
        [property: JsonPropertyName("city")] Ciudad? City);
    internal sealed record Paso(
        [property: JsonPropertyName("dt")] long Dt,
        [property: JsonPropertyName("main")] Principal? Main,
        [property: JsonPropertyName("rain")] Volumen? Rain = null,
        [property: JsonPropertyName("snow")] Volumen? Snow = null,
        [property: JsonPropertyName("wind")] Viento? Wind = null);
    internal sealed record Volumen([property: JsonPropertyName("3h")] decimal? TresHoras);
    internal sealed record Viento([property: JsonPropertyName("gust")] decimal? Gust);
    internal sealed record Principal(
        [property: JsonPropertyName("temp")] decimal Temp,
        [property: JsonPropertyName("temp_min")] decimal? TempMin,
        [property: JsonPropertyName("temp_max")] decimal? TempMax);
    internal sealed record Ciudad([property: JsonPropertyName("timezone")] int? Timezone);
}
