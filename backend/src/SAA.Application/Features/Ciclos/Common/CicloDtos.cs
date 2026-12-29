using SAA.Application.Features.Insumos.Queries.SimularInsumos;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Policies;
using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Ciclos.Common;

/// <summary>Marco de plantación tal como viaja en la API. Distancias en cm.</summary>
public sealed record MarcoDto(
    decimal DistanciaEntreSurcosCm,
    decimal DistanciaEntrePlantasCm,
    int HilerasPorBordo,
    int LineasCintaPorBordo);

/// <summary>Configuración del cultivo del ciclo, con los nombres para mostrar.</summary>
public sealed record ConfiguracionCicloDto(
    int TipoCultivoId,
    string Cultivo,
    int? VariedadCultivoId,
    string? Variedad,
    ModalidadSiembra Modalidad,
    int MesEstimadoInicio,
    TipoRiego Riego,
    decimal DistanciaEntreSurcosCm,
    decimal DistanciaEntrePlantasCm,
    decimal AnchoBordoCm,
    int HilerasPorBordo,
    int LineasCintaPorBordo);

/// <summary>
/// Ciclo productivo para el frontend: configuración, insumos calculados con la superficie actual
/// del lote (RF10), recomendación de cinta, advertencias y estimaciones simples.
/// PuedeEditar depende de quién pregunta (la seguridad real la aplica el caso de uso).
/// </summary>
public sealed record CicloDto(
    int Id,
    int LoteId,
    EstadoCiclo Estado,
    DateOnly? FechaSiembra,
    DateOnly? FechaEstimadaCosecha,
    int? VariacionCosechaDias,
    decimal? RendimientoProyectadoKg,
    decimal RendimientoProyectadoKgHa,
    decimal SuperficieHectareas,
    ConfiguracionCicloDto Configuracion,
    InsumosDto Insumos,
    string? RecomendacionCinta,
    IReadOnlyList<string> Advertencias,
    bool PuedeEditar,
    DateTimeOffset CreadoEn,
    DateTimeOffset ActualizadoEn);

internal static class MapeoCiclo
{
    public static MarcoPlantacion? AMarco(MarcoDto? m) => m is null
        ? null
        : MarcoPlantacion.Crear(m.DistanciaEntreSurcosCm, m.DistanciaEntrePlantasCm, m.HilerasPorBordo, m.LineasCintaPorBordo);

    public static CicloDto ADto(
        CicloProductivo ciclo, Lote lote, TipoCultivo cultivo, VariedadCultivo? variedad, int usuarioId, string rol)
    {
        var c = ciclo.Configuracion;
        var insumos = CalculadoraInsumos.Calcular(
            lote.SuperficieHectareas, c.Marco, c.Riego, c.Modalidad, cultivo.PesoMilSemillasG, cultivo.PoderGerminativoPct);

        // Mientras está planificado se controla el mes estimado; una vez sembrado ya no tiene sentido avisar.
        int? mes = ciclo.Estado == EstadoCiclo.Planificado ? c.MesEstimadoInicio : null;

        // RF17: rendimiento según la densidad real; si se aleja de la recomendada, se avisa
        var rendimiento = ciclo.EstimarRendimiento(lote, cultivo, variedad);
        var advertencias = RecomendacionesCultivo.Advertencias(cultivo, c.Riego, c.Modalidad, mes).ToList();
        if (rendimiento.Advertencia is { } avisoDensidad) advertencias.Add(avisoDensidad);

        return new CicloDto(
            ciclo.Id,
            ciclo.LoteId,
            ciclo.Estado,
            ciclo.FechaSiembra,
            ciclo.FechaEstimadaCosecha,
            ciclo.VariacionCosechaDias,
            rendimiento.KgTotal,
            rendimiento.KgPorHa,
            lote.SuperficieHectareas,
            new ConfiguracionCicloDto(
                cultivo.Id, cultivo.Nombre, variedad?.Id, variedad?.Nombre, c.Modalidad, c.MesEstimadoInicio, c.Riego,
                c.DistanciaEntreSurcosCm, c.DistanciaEntrePlantasCm, c.AnchoBordoCm, c.HilerasPorBordo, c.LineasCintaPorBordo),
            new InsumosDto(insumos.MetrosBordoPorHa, insumos.PlantasPorHa, insumos.PlantasTotales,
                insumos.KgSemillaTotal, insumos.MetrosCintaTotal, insumos.MetrosSurcoTotal),
            RecomendacionesCultivo.RecomendarCinta(cultivo, c.Riego),
            advertencias,
            ciclo.EstaActivo && PoliticaAccesoLote.PuedeEditar(rol, lote, usuarioId),
            ciclo.CreadoEn,
            ciclo.ActualizadoEn);
    }
}
