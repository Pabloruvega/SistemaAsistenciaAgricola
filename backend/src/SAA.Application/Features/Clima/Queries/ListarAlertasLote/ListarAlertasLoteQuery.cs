using MediatR;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Clima.Queries.ListarAlertasLote;

/// <summary>Últimas alertas climáticas de un lote, de la más reciente a la más antigua.</summary>
public sealed record ListarAlertasLoteQuery(int UsuarioId, string Rol, int LoteId, int Limite = 50) : IRequest<IReadOnlyList<AlertaClimaticaDto>>;

/// <summary>Valor y Umbral en °C, mm o km/h según el evento (Unidad lo indica).</summary>
public sealed record AlertaClimaticaDto(
    int Id,
    TipoEventoClimatico Evento,
    string Titulo,
    DateOnly FechaEvento,
    decimal ValorPronosticado,
    decimal Umbral,
    string Unidad,
    string AccionRecomendada,
    string Proveedor,
    DateTimeOffset DetectadaEn,
    DateTimeOffset? EmailEnviadoEn);
