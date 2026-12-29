using MediatR;

namespace SAA.Application.Features.Ciclos.Queries.ObtenerEstimacionCosecha;

/// <summary>RF16 / HU-16: fecha estimada de cosecha del ciclo activo, corregida por temperatura. Sin ciclo activo → 404.</summary>
public sealed record ObtenerEstimacionCosechaQuery(int UsuarioId, string Rol, int LoteId) : IRequest<EstimacionCosechaDto>;

/// <summary>
/// Resultado: "SinSiembra" (todavía no hay fecha de siembra), "PocosDatos", "SinClima" (no respondió la API:
/// solo ciclo vegetativo), "SinReferencia" o "Ajustada". Mensaje: explicación para el usuario.
/// AjusteDias positivo = más tarde que la fecha base.
/// </summary>
public sealed record EstimacionCosechaDto(
    DateOnly? FechaBase,
    DateOnly? FechaEstimada,
    int? VariacionDias,
    int AjusteDias,
    decimal? TemperaturaMediaC,
    decimal? TemperaturaNormalC,
    int DiasConDatos,
    string Resultado,
    string Mensaje);
