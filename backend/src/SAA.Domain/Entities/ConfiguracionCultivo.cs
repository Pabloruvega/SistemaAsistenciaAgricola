using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Entities;

/// <summary>
/// Parámetros técnicos de un ciclo productivo (tabla configuracion_cultivo, relación 1:1 con el ciclo).
/// Pertenece al agregado CicloProductivo: se crea y se modifica solo a través de él.
///
/// Reglas:
///  - Al crearla, el marco de plantación y el riego que no indique el usuario se precargan con los
///    recomendados del cultivo (HU-09). Después el usuario los puede cambiar.
///  - La variedad, si se indica, tiene que ser del mismo cultivo y estar activa.
///  - Con riego por surco no hay cinta (0 líneas); con goteo hay 1 o 2 líneas por bordo.
///  - El ancho de bordo no se guarda: lo delimita la distancia entre surcos (ver MarcoPlantacion).
///  - Un mes de inicio fuera de los recomendados NO se rechaza: se advierte (RecomendacionesCultivo).
/// </summary>
public class ConfiguracionCultivo : BaseEntity
{
    public int CicloId { get; private set; }
    public int TipoCultivoId { get; private set; }
    public int? VariedadCultivoId { get; private set; }
    public ModalidadSiembra Modalidad { get; private set; }
    public int MesEstimadoInicio { get; private set; }

    public decimal DistanciaEntreSurcosCm { get; private set; }
    public decimal DistanciaEntrePlantasCm { get; private set; }
    public int HilerasPorBordo { get; private set; }
    public TipoRiego Riego { get; private set; }
    public int LineasCintaPorBordo { get; private set; }

    /// <summary>El marco se guarda en columnas sueltas y se reconstruye como Value Object.</summary>
    public MarcoPlantacion Marco =>
        MarcoPlantacion.Crear(DistanciaEntreSurcosCm, DistanciaEntrePlantasCm, HilerasPorBordo, LineasCintaPorBordo);

    public decimal AnchoBordoCm => DistanciaEntreSurcosCm;

    private ConfiguracionCultivo() { } // requerido por EF Core

    /// <summary>
    /// Crea la configuración. Si <paramref name="marco"/> o <paramref name="riego"/> son null se usan los
    /// recomendados del cultivo.
    /// </summary>
    internal static ConfiguracionCultivo Crear(
        TipoCultivo cultivo, VariedadCultivo? variedad, ModalidadSiembra modalidad, int mesEstimadoInicio,
        MarcoPlantacion? marco, TipoRiego? riego)
    {
        var configuracion = new ConfiguracionCultivo();
        configuracion.Aplicar(cultivo, variedad, modalidad, mesEstimadoInicio, marco, riego,
            cultivoYaElegido: false, variedadYaElegida: false);
        return configuracion;
    }

    /// <summary>
    /// Reemplaza todos los parámetros (el usuario los envía completos al editar). Si el cultivo o la
    /// variedad se desactivaron en el catálogo después de elegirlos, el ciclo los conserva.
    /// </summary>
    internal void Actualizar(
        TipoCultivo cultivo, VariedadCultivo? variedad, ModalidadSiembra modalidad, int mesEstimadoInicio,
        MarcoPlantacion marco, TipoRiego riego)
    {
        ArgumentNullException.ThrowIfNull(marco);
        ArgumentNullException.ThrowIfNull(cultivo);
        Aplicar(cultivo, variedad, modalidad, mesEstimadoInicio, marco, riego,
            cultivoYaElegido: cultivo.Id == TipoCultivoId,
            variedadYaElegida: variedad is not null && variedad.Id == VariedadCultivoId);
    }

    /// <summary>Lo usa el ciclo para comprobar que le pasaron el cultivo de esta configuración.</summary>
    internal void ExigirCultivo(TipoCultivo cultivo, VariedadCultivo? variedad)
    {
        if (cultivo.Id != TipoCultivoId)
            throw new DomainRuleException("El cultivo indicado no es el de la configuración del ciclo.");
        if (variedad?.Id != VariedadCultivoId)
            throw new DomainRuleException("La variedad indicada no es la de la configuración del ciclo.");
    }

    private void Aplicar(
        TipoCultivo cultivo, VariedadCultivo? variedad, ModalidadSiembra modalidad, int mesEstimadoInicio,
        MarcoPlantacion? marco, TipoRiego? riego, bool cultivoYaElegido, bool variedadYaElegida)
    {
        ArgumentNullException.ThrowIfNull(cultivo);
        if (!cultivo.Activo && !cultivoYaElegido)
            throw new DomainRuleException($"El cultivo {cultivo.Nombre} no está disponible.");
        if (variedad is not null)
        {
            if (variedad.TipoCultivoId != cultivo.Id)
                throw new DomainRuleException($"La variedad {variedad.Nombre} no corresponde al cultivo {cultivo.Nombre}.");
            if (!variedad.Activo && !variedadYaElegida)
                throw new DomainRuleException($"La variedad {variedad.Nombre} no está disponible.");
        }
        if (!Enum.IsDefined(modalidad))
            throw new DomainRuleException("La modalidad de siembra no es válida.");
        if (mesEstimadoInicio is < 1 or > 12)
            throw new DomainRuleException("El mes estimado de inicio debe estar entre 1 y 12.");

        var riegoFinal = riego ?? cultivo.RiegoRecomendado;
        if (!Enum.IsDefined(riegoFinal))
            throw new DomainRuleException("El tipo de riego no es válido.");

        var marcoFinal = marco is null
            ? MarcoPrecargado(cultivo, riegoFinal)
            : AjustarCinta(marco, riegoFinal);

        TipoCultivoId = cultivo.Id;
        VariedadCultivoId = variedad?.Id;
        Modalidad = modalidad;
        MesEstimadoInicio = mesEstimadoInicio;
        Riego = riegoFinal;
        DistanciaEntreSurcosCm = marcoFinal.DistanciaEntreSurcosCm;
        DistanciaEntrePlantasCm = marcoFinal.DistanciaEntrePlantasCm;
        HilerasPorBordo = marcoFinal.HilerasPorBordo;
        LineasCintaPorBordo = marcoFinal.LineasCintaPorBordo;
    }

    /// <summary>Marco recomendado del cultivo; si el riego elegido es goteo, con las líneas de cinta recomendadas (o 1).</summary>
    private static MarcoPlantacion MarcoPrecargado(TipoCultivo cultivo, TipoRiego riego)
    {
        var recomendado = cultivo.MarcoRecomendado();
        var lineas = riego == TipoRiego.Goteo ? cultivo.LineasCintaPorBordoRecomendadas ?? 1 : 0;
        return MarcoPlantacion.Crear(recomendado.DistanciaEntreSurcosCm, recomendado.DistanciaEntrePlantasCm,
            recomendado.HilerasPorBordo, lineas);
    }

    /// <summary>Con surco la cinta no aplica (0 líneas); con goteo el usuario tiene que indicar 1 o 2.</summary>
    private static MarcoPlantacion AjustarCinta(MarcoPlantacion marco, TipoRiego riego)
    {
        if (riego == TipoRiego.Surco)
            return marco.LineasCintaPorBordo == 0
                ? marco
                : MarcoPlantacion.Crear(marco.DistanciaEntreSurcosCm, marco.DistanciaEntrePlantasCm, marco.HilerasPorBordo, 0);
        if (marco.LineasCintaPorBordo == 0)
            throw new DomainRuleException("Con riego por goteo hay que indicar al menos una línea de cinta por bordo.");
        return marco;
    }
}
