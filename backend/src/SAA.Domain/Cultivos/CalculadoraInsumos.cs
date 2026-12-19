using SAA.Domain.Common;

namespace SAA.Domain.Cultivos;

/// <summary>Resultado del cálculo de insumos (RF10). Los valores se devuelven redondeados para mostrar.</summary>
public sealed record ResultadoInsumos(
    decimal MetrosBordoPorHa,
    decimal PlantasPorHa,
    decimal PlantasTotales,
    decimal? KgSemillaTotal,
    decimal? MetrosCintaTotal,
    decimal? MetrosSurcoTotal);

/// <summary>
/// Servicio de dominio puro (sin base de datos ni dependencias externas): calcula los insumos
/// a partir de la superficie y el marco de plantación. Lo usan el cálculo guardado del lote (RF10)
/// y el simulador de bordos (RF11).
///
/// Fórmulas (D y d en metros, S en hectáreas):
///   L_ha    = 10 000 / D                 metros de bordo por hectárea
///   P_ha    = L_ha * hileras / d         plantas por hectárea
///   P_total = P_ha * S
///   Cinta   = L_ha * lineasCinta * S     (riego por goteo)
///   Surco   = L_ha * S                   (riego por surco)
///   kg      = P_total / (PG / 100) * PMS / 1 000 000   (siembra directa)
///
/// No descuenta cabeceras ni caminos internos: es una estimación levemente por exceso.
/// </summary>
public static class CalculadoraInsumos
{
    private const decimal MetrosCuadradosPorHa = 10_000m;

    public static ResultadoInsumos Calcular(
        decimal superficieHa,
        MarcoPlantacion marco,
        TipoRiego riego,
        ModalidadSiembra modalidad,
        decimal? pesoMilSemillasG,
        decimal? poderGerminativoPct)
    {
        if (superficieHa <= 0)
            throw new DomainException("La superficie debe ser mayor que cero.");
        if (riego == TipoRiego.Goteo && marco.LineasCintaPorBordo == 0)
            throw new DomainException("Con riego por goteo hay que indicar al menos una línea de cinta por bordo.");

        decimal distanciaSurcosM = marco.DistanciaEntreSurcosCm / 100m;
        decimal distanciaPlantasM = marco.DistanciaEntrePlantasCm / 100m;

        decimal metrosBordoPorHa = MetrosCuadradosPorHa / distanciaSurcosM;
        decimal plantasPorHa = metrosBordoPorHa * marco.HilerasPorBordo / distanciaPlantasM;
        decimal plantasTotales = plantasPorHa * superficieHa;

        decimal? kgSemilla = null;
        if (modalidad == ModalidadSiembra.SiembraDirecta && pesoMilSemillasG is > 0 && poderGerminativoPct is > 0)
        {
            decimal semillasNecesarias = plantasTotales / (poderGerminativoPct.Value / 100m);
            kgSemilla = semillasNecesarias * pesoMilSemillasG.Value / 1_000_000m;
        }

        decimal? metrosCinta = riego == TipoRiego.Goteo
            ? metrosBordoPorHa * marco.LineasCintaPorBordo * superficieHa
            : null;

        decimal? metrosSurco = riego == TipoRiego.Surco
            ? metrosBordoPorHa * superficieHa
            : null;

        return new ResultadoInsumos(
            MetrosBordoPorHa: Math.Round(metrosBordoPorHa, 0),
            PlantasPorHa: Math.Round(plantasPorHa, 0),
            PlantasTotales: Math.Round(plantasTotales, 0),
            KgSemillaTotal: kgSemilla is null ? null : Math.Round(kgSemilla.Value, 2),
            MetrosCintaTotal: metrosCinta is null ? null : Math.Round(metrosCinta.Value, 0),
            MetrosSurcoTotal: metrosSurco is null ? null : Math.Round(metrosSurco.Value, 0));
    }
}
