using MediatR;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Clima.Queries.ObtenerPronosticoLote;

/// <summary>
/// Pronóstico de los próximos días para un lote y sus riesgos (RF12): lluvia intensa y viento fuerte con
/// umbrales generales y, si tiene un ciclo en curso o planificado, helada y calor según su cultivo.
/// Solo consulta: no guarda ni envía alertas.
/// </summary>
public sealed record ObtenerPronosticoLoteQuery(int UsuarioId, string Rol, int LoteId, int Dias = 3) : IRequest<PronosticoLoteDto>;

public sealed record DiaPronosticoDto(DateOnly Fecha, decimal MinimaC, decimal MaximaC, decimal? PrecipitacionMm, decimal? RafagaMaximaKmh);

/// <summary>Valor y Umbral: °C (helada, calor), mm (lluvia) o km/h (viento), según el evento.</summary>
public sealed record RiesgoDto(TipoEventoClimatico Evento, DateOnly Fecha, decimal ValorPronosticado, decimal Umbral);

/// <summary>Proveedor: "Open-Meteo" u "OpenWeatherMap"; la pantalla debe citarlo (licencias de los datos).</summary>
public sealed record PronosticoLoteDto(
    int LoteId,
    double Latitud,
    double Longitud,
    string Proveedor,
    IReadOnlyList<DiaPronosticoDto> Dias,
    string? Cultivo,
    decimal? UmbralHeladaC,
    decimal? UmbralCalorC,
    decimal UmbralLluviaMm,
    decimal UmbralVientoKmh,
    IReadOnlyList<RiesgoDto> Riesgos);
