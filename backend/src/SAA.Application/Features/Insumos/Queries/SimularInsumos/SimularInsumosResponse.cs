namespace SAA.Application.Features.Insumos.Queries.SimularInsumos;

/// <summary>Respuesta del simulador. Es un DTO: nunca se devuelven tipos del dominio a la API.</summary>
public sealed record SimularInsumosResponse(
    string Cultivo,
    decimal AnchoBordoCm,
    InsumosDto Insumos,
    string? RecomendacionCinta,
    IReadOnlyList<string> Advertencias);

/// <summary>Cantidades calculadas (RF10), ya redondeadas para mostrar.</summary>
public sealed record InsumosDto(
    decimal MetrosBordoPorHa,
    decimal PlantasPorHa,
    decimal PlantasTotales,
    decimal? KgSemillaTotal,
    decimal? MetrosCintaTotal,
    decimal? MetrosSurcoTotal);
