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

    /// <summary>Nombre científico de la especie (opcional), por ejemplo "Allium cepa".</summary>
    public string? NombreCientifico { get; private set; }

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

    /// <summary>
    /// Meses (1 a 12) en los que se puede iniciar el cultivo: siembra, plantación o trasplante.
    /// Vacío significa que no hay restricción. Valida el mes estimado de inicio de la configuración (RF09).
    /// </summary>
    public int[] MesesInicioValidos { get; private set; } = [];

    /// <summary>Un cultivo inactivo deja de ofrecerse, pero se conserva para los ciclos que ya lo usan.</summary>
    public bool Activo { get; private set; } = true;

    // Sensibilidad climática (Fase 4, RF12). Se comparan con el pronóstico de cada lote.
    /// <summary>
    /// Riesgo de helada cuando la mínima del aire pronosticada (a 2 m) es menor o igual a este valor, en °C.
    /// Nulo = el cultivo no tiene umbral propio (por ejemplo, porque tolera heladas y no hay un valor con fuente):
    /// sus lotes reciben solo las alertas oficiales del SMN.
    /// </summary>
    public decimal? UmbralHeladaC { get; private set; }

    /// <summary>Riesgo de calor extremo cuando la máxima pronosticada es mayor o igual a este valor, en °C. Nulo = sin umbral.</summary>
    public decimal? UmbralCalorC { get; private set; }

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
        decimal rendimientoTipicoKgHa,
        string? nombreCientifico = null,
        IEnumerable<int>? mesesInicioValidos = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainRuleException("El cultivo debe tener nombre.");
        if (cicloVegetativoDias <= 0)
            throw new DomainRuleException("El ciclo vegetativo debe ser mayor que cero.");
        if (variacionCicloDias < 0)
            throw new DomainRuleException("La variación del ciclo no puede ser negativa.");
        if (rendimientoTipicoKgHa <= 0)
            throw new DomainRuleException("El rendimiento típico debe ser mayor que cero.");
        if (poderGerminativoPct is <= 0 or > 100)
            throw new DomainRuleException("El poder germinativo debe estar entre 1 y 100 %.");
        if (pesoMilSemillasG is <= 0)
            throw new DomainRuleException("El peso de mil semillas debe ser mayor que cero.");
        if (riegoRecomendado == TipoRiego.Goteo && distanciaEntreGoterosRecomendadaCm is null)
            throw new DomainRuleException("Un cultivo con riego por goteo recomendado debe indicar la distancia entre goteros.");

        var meses = (mesesInicioValidos ?? []).Distinct().Order().ToArray();
        if (meses.Any(m => m is < 1 or > 12))
            throw new DomainRuleException("Los meses de inicio deben estar entre 1 y 12.");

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
            RendimientoTipicoKgHa = rendimientoTipicoKgHa,
            NombreCientifico = string.IsNullOrWhiteSpace(nombreCientifico) ? null : nombreCientifico.Trim(),
            MesesInicioValidos = meses
        };
    }

    /// <summary>Indica si el cultivo se puede iniciar en ese mes. Sin meses cargados, cualquier mes es válido.</summary>
    public bool EsMesDeInicioValido(int mes) =>
        mes is >= 1 and <= 12 && (MesesInicioValidos.Length == 0 || MesesInicioValidos.Contains(mes));

    /// <summary>
    /// Define los umbrales de helada y calor (los carga el seed o el Super Administrador).
    /// Cualquiera de los dos puede quedar nulo: entonces no se evalúa ese riesgo para el cultivo.
    /// </summary>
    public void DefinirSensibilidadClimatica(decimal? umbralHeladaC, decimal? umbralCalorC)
    {
        if (umbralHeladaC is < -30 or > 15)
            throw new DomainRuleException("El umbral de helada debe estar entre -30 y 15 °C.");
        if (umbralCalorC is < 15 or > 60)
            throw new DomainRuleException("El umbral de calor debe estar entre 15 y 60 °C.");
        if (umbralHeladaC is not null && umbralCalorC is not null && umbralHeladaC >= umbralCalorC)
            throw new DomainRuleException("El umbral de helada debe ser menor que el de calor.");
        UmbralHeladaC = umbralHeladaC;
        UmbralCalorC = umbralCalorC;
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;

    /// <summary>Marco de plantación recomendado, usado para precargar la configuración (HU-09).</summary>
    public MarcoPlantacion MarcoRecomendado() => MarcoPlantacion.Crear(
        DistanciaEntreSurcosRecomendadaCm,
        DistanciaEntrePlantasRecomendadaCm,
        HilerasPorBordoRecomendadas,
        RiegoRecomendado == TipoRiego.Goteo ? LineasCintaPorBordoRecomendadas ?? 1 : 0);

    public bool PermiteCalcularKgSemilla => PesoMilSemillasG is not null && PoderGerminativoPct is not null;
}
