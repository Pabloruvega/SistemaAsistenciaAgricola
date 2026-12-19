namespace SAA.Domain.Services;

/// <summary>Resultado del cálculo de insumos (RF10). Los valores se devuelven redondeados para mostrar.</summary>
public sealed record ResultadoInsumos(
    decimal MetrosBordoPorHa,
    decimal PlantasPorHa,
    decimal PlantasTotales,
    decimal? KgSemillaTotal,
    decimal? MetrosCintaTotal,
    decimal? MetrosSurcoTotal);
