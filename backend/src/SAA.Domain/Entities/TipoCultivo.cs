using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Entities;

/// <summary>
/// Catálogo maestro de cultivos (tabla tipo_cultivo). Es la fuente de los valores recomendados
/// que se precargan en ConfiguracionCultivo y que el usuario puede modificar.
/// </summary>
public class TipoCultivo : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;

    // Ciclo vegetativo (RF16)
    public int CicloVegetativoDias { get; private set; }
    public int VariacionCicloDias { get; private set; }

    // Marco de plantación recomendado (RF09), en cm
    public decimal DistanciaEntreSurcosRecomendadaCm { get; private set; }
    public decimal DistanciaEntrePlantasRecomendadaCm { get; private set; }
    public int HilerasPorBordoRecomendadas { get; private set; }

    // Riego recomendado (RF10)
    public TipoRiego RiegoRecomendado { get; private set; }
    public decimal? DistanciaEntreGoterosRecomendadaCm { get; private set; }
    public int? LineasCintaPorBordoRecomendadas { get; private set; }

    // Datos para pasar de plantas a kg de semilla en siembra directa
    /// <summary>Peso de mil semillas en gramos. Nulo si el cultivo solo se implanta por trasplante.</summary>
    public decimal? PesoMilSemillasG { get; private set; }

    /// <summary>Poder germinativo en porcentaje (1 a 100).</summary>
    public decimal? PoderGerminativoPct { get; private set; }

    // Rendimiento típico (RF17)
    public decimal RendimientoTipicoKgHa { get; private set; }

    // Fase 4: aquí se agregarán los umbrales de sensibilidad climática (helada, calor, etc.)

    private TipoCultivo() { } // requerido por EF Core

    /// <summary>Factory method: única forma de crear un cultivo válido.</summary>
    public static TipoCultivo Crear(
        string nombre,
        int cicloVegetativoDias,
        int variacionCicloDias,
        decimal distanciaEntreSurcosRecomendadaCm,
        decimal distanciaEntrePlantasRecomendadaCm,
        int hilerasPorBordoRecomendadas,
        TipoRiego riegoRecomendado,
        decimal? distanciaEntreGoterosRecomendadaCm,
        int? lineasCintaPorBordoRecomendadas,
        decimal? pesoMilSemillasG,
        decimal? poderGerminativoPct,
        decimal rendimientoTipicoKgHa)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainRuleException("El cultivo debe tener nombre.");
        if (poderGerminativoPct is <= 0 or > 100)
            throw new DomainRuleException("El poder germinativo debe estar entre 1 y 100 %.");
        if (pesoMilSemillasG is <= 0)
            throw new DomainRuleException("El peso de mil semillas debe ser mayor que cero.");
        if (riegoRecomendado == TipoRiego.Goteo && distanciaEntreGoterosRecomendadaCm is null)
            throw new DomainRuleException("Un cultivo con riego por goteo recomendado debe indicar la distancia entre goteros.");

        return new TipoCultivo
        {
            Nombre = nombre.Trim(),
            CicloVegetativoDias = cicloVegetativoDias,
            VariacionCicloDias = variacionCicloDias,
            DistanciaEntreSurcosRecomendadaCm = distanciaEntreSurcosRecomendadaCm,
            DistanciaEntrePlantasRecomendadaCm = distanciaEntrePlantasRecomendadaCm,
            HilerasPorBordoRecomendadas = hilerasPorBordoRecomendadas,
            RiegoRecomendado = riegoRecomendado,
            DistanciaEntreGoterosRecomendadaCm = distanciaEntreGoterosRecomendadaCm,
            LineasCintaPorBordoRecomendadas = lineasCintaPorBordoRecomendadas,
            PesoMilSemillasG = pesoMilSemillasG,
            PoderGerminativoPct = poderGerminativoPct,
            RendimientoTipicoKgHa = rendimientoTipicoKgHa
        };
    }

    /// <summary>Marco de plantación recomendado, usado para precargar la configuración (HU-09).</summary>
    public MarcoPlantacion MarcoRecomendado() => MarcoPlantacion.Crear(
        DistanciaEntreSurcosRecomendadaCm,
        DistanciaEntrePlantasRecomendadaCm,
        HilerasPorBordoRecomendadas,
        RiegoRecomendado == TipoRiego.Goteo ? LineasCintaPorBordoRecomendadas ?? 1 : 0);

    public bool PermiteCalcularKgSemilla => PesoMilSemillasG is not null && PoderGerminativoPct is not null;
}
