using SAA.Domain.Enums;

namespace SAA.Api.Requests;

/// <summary>
/// Cuerpo de POST api/lotes/{loteId}/ciclo/aplicaciones. FechaAplicacion: "2026-12-20".
/// Unidad: "LitrosPorHectarea" o "KilosPorHectarea".
/// </summary>
public sealed record RegistrarAplicacionRequest(
    int ProductoId,
    decimal Dosis,
    UnidadMedida Unidad,
    DateOnly FechaAplicacion,
    string? Observaciones);
