using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Services;

/// <summary>
/// RF17 / HU-17: rendimiento esperado en kg por hectárea y totales, según la densidad real de plantas
/// y la superficie georreferenciada.
///
///   factor = P_ha real / P_ha recomendada        (P_ha con la fórmula de CalculadoraInsumos)
///   kg/ha  = rendimiento típico (cultivo o variedad) × factor
///   kg     = kg/ha × superficie
///
/// Simplificación (va al TFT): el rendimiento típico corresponde al marco recomendado y se escala en
/// proporción a las plantas por hectárea. En la realidad la producción no crece ni baja en la misma
/// proporción que la densidad (más plantas compiten por agua, luz y nutrientes), por eso se avisa
/// cuando la densidad se aleja de la recomendada más que la tolerancia.
/// </summary>
public static class EstimadorRendimiento
{
    /// <summary>SUPUESTO: ±20 % respecto de la densidad recomendada. Sin fuente; ajustable.</summary>
    public const decimal ToleranciaDensidad = 0.20m;

    public static EstimacionRendimiento Estimar(
        decimal superficieHa, MarcoPlantacion marcoReal, MarcoPlantacion marcoRecomendado, decimal rendimientoTipicoKgHa)
    {
        ArgumentNullException.ThrowIfNull(marcoReal);
        ArgumentNullException.ThrowIfNull(marcoRecomendado);
        if (superficieHa <= 0) throw new DomainRuleException("La superficie debe ser mayor que cero.");
        if (rendimientoTipicoKgHa <= 0) throw new DomainRuleException("El cultivo no tiene un rendimiento típico válido.");

        var plantasReal = CalculadoraInsumos.PlantasPorHa(marcoReal);
        var plantasRecomendadas = CalculadoraInsumos.PlantasPorHa(marcoRecomendado);
        var factor = plantasReal / plantasRecomendadas;

        var kgHa = Math.Round(rendimientoTipicoKgHa * factor, 0);
        var kgTotal = Math.Round(rendimientoTipicoKgHa * factor * superficieHa, 0);

        string? advertencia = null;
        var desvio = factor - 1m;
        if (Math.Abs(desvio) > ToleranciaDensidad)
        {
            var pct = Math.Round(Math.Abs(desvio) * 100m, 0);
            advertencia =
                $"La densidad ({Miles(plantasReal)} plantas/ha) está un {pct} % {(desvio > 0 ? "por encima" : "por debajo")} " +
                $"de la recomendada ({Miles(plantasRecomendadas)} plantas/ha). El rendimiento se estimó en proporción a las plantas " +
                "y puede no cumplirse: la producción no cambia en la misma proporción que la densidad.";
        }

        return new EstimacionRendimiento(kgHa, kgTotal, Math.Round(plantasReal, 0), Math.Round(plantasRecomendadas, 0),
            Math.Round(factor, 3), advertencia);
    }

    /// <summary>"38.000": separador de miles con punto, sin depender de la cultura del servidor.</summary>
    private static string Miles(decimal valor) =>
        Math.Round(valor, 0).ToString("#,0", System.Globalization.CultureInfo.InvariantCulture).Replace(',', '.');
}

/// <summary>Factor = plantas reales / recomendadas. Advertencia: null si la densidad está dentro de la tolerancia.</summary>
public sealed record EstimacionRendimiento(
    decimal KgPorHa,
    decimal KgTotal,
    decimal PlantasPorHaReal,
    decimal PlantasPorHaRecomendadas,
    decimal FactorDensidad,
    string? Advertencia);
