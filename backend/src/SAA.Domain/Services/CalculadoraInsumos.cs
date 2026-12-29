using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Services;

/// <summary>
/// Servicio de dominio: calcula los insumos combinando la superficie del lote, el marco de
/// plantación y los datos del cultivo. Es una regla que no pertenece a una sola entidad,
/// por eso vive en Services/ (Unidad 3). No accede a base de datos ni a nada externo.
/// Lo usan el cálculo guardado del lote (RF10) y el simulador de bordos (RF11).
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

    /// <summary>L_ha = 10 000 / D (D en metros). Sin redondear.</summary>
    public static decimal MetrosBordoPorHa(MarcoPlantacion marco) =>
        MetrosCuadradosPorHa / (marco.DistanciaEntreSurcosCm / 100m);

    /// <summary>P_ha = L_ha * hileras / d (d en metros). Sin redondear. Lo usa también la estimación de rendimiento.</summary>
    public static decimal PlantasPorHa(MarcoPlantacion marco) =>
        MetrosBordoPorHa(marco) * marco.HilerasPorBordo / (marco.DistanciaEntrePlantasCm / 100m);

    public static ResultadoInsumos Calcular(
        decimal superficieHa,
        MarcoPlantacion marco,
        TipoRiego riego,
        ModalidadSiembra modalidad,
        decimal? pesoMilSemillasG,
        decimal? poderGerminativoPct)
    {
        if (superficieHa <= 0)
            throw new DomainRuleException("La superficie debe ser mayor que cero.");
        if (riego == TipoRiego.Goteo && marco.LineasCintaPorBordo == 0)
            throw new DomainRuleException("Con riego por goteo hay que indicar al menos una línea de cinta por bordo.");

        decimal metrosBordoPorHa = MetrosBordoPorHa(marco);
        decimal plantasPorHa = PlantasPorHa(marco);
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
