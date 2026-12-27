using MediatR;

namespace SAA.Application.Features.Cultivos.Queries.ListarCatalogoCultivos;

/// <summary>
/// Catálogo de cultivos activos con sus variedades y valores recomendados.
/// Lo usan el simulador de bordos (RF11) y la configuración del cultivo (RF09) para precargar valores.
/// El catálogo es de solo lectura para todos los usuarios (alcance del TFT).
/// </summary>
public sealed record ListarCatalogoCultivosQuery : IRequest<IReadOnlyList<TipoCultivoDto>>;

/// <summary>Cultivo del catálogo con sus valores recomendados. Distancias en cm.</summary>
public sealed record TipoCultivoDto(
    int Id,
    string Nombre,
    string? NombreCientifico,
    int CicloVegetativoDias,
    int VariacionCicloDias,
    decimal DistanciaEntreSurcosCm,
    decimal DistanciaEntrePlantasCm,
    int HilerasPorBordo,
    string RiegoRecomendado,
    decimal? DistanciaEntreGoterosCm,
    int? LineasCintaPorBordo,
    decimal? PesoMilSemillasG,
    decimal? PoderGerminativoPct,
    decimal RendimientoTipicoKgHa,
    IReadOnlyList<int> MesesInicioValidos,
    IReadOnlyList<VariedadCultivoDto> Variedades,
    decimal? UmbralHeladaC = null,
    decimal? UmbralCalorC = null);

/// <summary>
/// Variedad con sus valores ya resueltos: si la variedad no tiene un dato propio, se informa el del cultivo.
/// Los indicadores "Propio" dicen cuál de los dos es, para poder mostrarlo en pantalla.
/// </summary>
public sealed record VariedadCultivoDto(
    int Id,
    string Nombre,
    string? Obtentor,
    int CicloVegetativoDias,
    bool CicloPropio,
    int VariacionCicloDias,
    decimal RendimientoTipicoKgHa,
    bool RendimientoPropio);
