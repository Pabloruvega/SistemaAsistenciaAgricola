using MediatR;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Clima.Queries.ObtenerPronosticoLote;

/// <summary>
/// Pronóstico de los próximos días para un lote y, si tiene un ciclo en curso o planificado, los riesgos
/// de helada y calor según los umbrales de su cultivo (RF12). Solo consulta: no guarda ni envía alertas.
/// </summary>
public sealed record ObtenerPronosticoLoteQuery(int UsuarioId, string Rol, int LoteId, int Dias = 3) : IRequest<PronosticoLoteDto>;

public sealed record DiaPronosticoDto(DateOnly Fecha, decimal MinimaC, decimal MaximaC);

public sealed record RiesgoDto(TipoEventoClimatico Evento, DateOnly Fecha, decimal ValorPronosticadoC, decimal UmbralC);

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
    IReadOnlyList<RiesgoDto> Riesgos);
