using SAA.Domain.Services;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Entities;

/// <summary>
/// Campaña agrícola de un lote (tabla ciclo_productivo). Es la raíz del agregado: la configuración
/// del cultivo (1:1) se crea y se modifica a través de él.
///
/// Estados (Fase 3): Planificado → EnCurso al registrar la fecha real de siembra o trasplante.
/// El paso a Cosechado es el cierre de cosecha de la Fase 5.
///
/// Reglas:
///  - Un lote tiene a lo sumo un ciclo activo (Planificado o EnCurso). Lo controla el caso de uso
///    y, además, un índice único parcial en la base.
///  - Solo se planifica sobre un lote activo.
///  - La fecha de siembra no puede ser futura.
///  - Una vez sembrado no se puede cambiar el cultivo ni la variedad (sí el marco, el riego y la modalidad).
///  - Estimaciones simples (Fase 3), que la Fase 5 refina con clima y densidad (HU-16, HU-17):
///      fecha estimada de cosecha = fecha de siembra + ciclo de la variedad (o del cultivo), ± su variación
///      rendimiento proyectado    = rendimiento típico de la variedad (o del cultivo) × hectáreas del lote
/// </summary>
public class CicloProductivo : BaseEntity
{
    public int LoteId { get; private set; }
    public EstadoCiclo Estado { get; private set; }
    public DateOnly? FechaSiembra { get; private set; }
    public DateOnly? FechaEstimadaCosecha { get; private set; }
    public int? VariacionCosechaDias { get; private set; }
    public decimal? RendimientoProyectadoKg { get; private set; }
    public int CreadoPorId { get; private set; }
    public DateTimeOffset CreadoEn { get; private set; }
    public DateTimeOffset ActualizadoEn { get; private set; }

    public ConfiguracionCultivo Configuracion { get; private set; } = null!;

    public bool EstaActivo => Estado != EstadoCiclo.Cosechado;

    private CicloProductivo() { } // requerido por EF Core

    /// <summary>
    /// Crea el ciclo en estado Planificado con su configuración. Marco y riego en null = recomendados del cultivo.
    /// </summary>
    public static CicloProductivo Planificar(
        Lote lote, TipoCultivo cultivo, VariedadCultivo? variedad, ModalidadSiembra modalidad,
        int mesEstimadoInicio, MarcoPlantacion? marco, TipoRiego? riego, int creadoPorId, DateTimeOffset ahora)
    {
        ArgumentNullException.ThrowIfNull(lote);
        if (!lote.EstaActivo)
            throw new DomainRuleException("El lote fue eliminado: no se le puede crear un ciclo.");

        var ciclo = new CicloProductivo
        {
            LoteId = lote.Id,
            Estado = EstadoCiclo.Planificado,
            CreadoPorId = creadoPorId,
            CreadoEn = ahora,
            ActualizadoEn = ahora,
            Configuracion = ConfiguracionCultivo.Crear(cultivo, variedad, modalidad, mesEstimadoInicio, marco, riego)
        };
        ciclo.Recalcular(lote, cultivo, variedad);
        return ciclo;
    }

    /// <summary>Modifica la configuración y recalcula las estimaciones.</summary>
    public void CambiarConfiguracion(
        Lote lote, TipoCultivo cultivo, VariedadCultivo? variedad, ModalidadSiembra modalidad,
        int mesEstimadoInicio, MarcoPlantacion marco, TipoRiego riego, DateTimeOffset ahora)
    {
        ExigirActivo();
        ExigirLote(lote);
        if (Estado == EstadoCiclo.EnCurso
            && (cultivo.Id != Configuracion.TipoCultivoId || variedad?.Id != Configuracion.VariedadCultivoId))
            throw new DomainRuleException("El ciclo ya está en curso: no se puede cambiar el cultivo ni la variedad.");

        Configuracion.Actualizar(cultivo, variedad, modalidad, mesEstimadoInicio, marco, riego);
        Recalcular(lote, cultivo, variedad);
        ActualizadoEn = ahora;
    }

    /// <summary>Registra la fecha real de siembra o trasplante: el ciclo pasa a EnCurso.</summary>
    public void Iniciar(DateOnly fechaSiembra, Lote lote, TipoCultivo cultivo, VariedadCultivo? variedad, DateTimeOffset ahora)
    {
        if (Estado != EstadoCiclo.Planificado)
            throw new DomainRuleException("Solo se puede registrar la siembra de un ciclo planificado.");
        ExigirLote(lote);
        if (fechaSiembra > DateOnly.FromDateTime(ahora.UtcDateTime))
            throw new DomainRuleException("La fecha de siembra no puede ser posterior a hoy.");

        FechaSiembra = fechaSiembra;
        Estado = EstadoCiclo.EnCurso;
        Recalcular(lote, cultivo, variedad);
        ActualizadoEn = ahora;
    }

    /// <summary>
    /// Recalcula las estimaciones con los datos actuales (por ejemplo, si cambió la superficie del lote).
    /// No modifica ActualizadoEn: no es una acción del usuario sobre el ciclo.
    /// </summary>
    public void Recalcular(Lote lote, TipoCultivo cultivo, VariedadCultivo? variedad)
    {
        ExigirLote(lote);
        Configuracion.ExigirCultivo(cultivo, variedad);

        RendimientoProyectadoKg = EstimarRendimiento(lote, cultivo, variedad).KgTotal;

        if (FechaSiembra is { } siembra)
        {
            var ciclo = variedad?.CicloEfectivoDias(cultivo) ?? cultivo.CicloVegetativoDias;
            FechaEstimadaCosecha = siembra.AddDays(ciclo);
            VariacionCosechaDias = variedad?.VariacionEfectivaDias(cultivo) ?? cultivo.VariacionCicloDias;
        }
        else
        {
            FechaEstimadaCosecha = null;
            VariacionCosechaDias = null;
        }
    }

    /// <summary>RF17: rendimiento según la densidad real del marco configurado (ver EstimadorRendimiento).</summary>
    public EstimacionRendimiento EstimarRendimiento(Lote lote, TipoCultivo cultivo, VariedadCultivo? variedad)
    {
        var rendimientoTipicoKgHa = variedad?.RendimientoEfectivoKgHa(cultivo) ?? cultivo.RendimientoTipicoKgHa;
        return EstimadorRendimiento.Estimar(lote.SuperficieHectareas, Configuracion.Marco, cultivo.MarcoRecomendado(), rendimientoTipicoKgHa);
    }

    private void ExigirActivo()
    {
        if (!EstaActivo) throw new DomainRuleException("El ciclo ya fue cosechado y no se puede modificar.");
    }

    private void ExigirLote(Lote lote)
    {
        ArgumentNullException.ThrowIfNull(lote);
        if (lote.Id != LoteId) throw new DomainRuleException("El lote indicado no es el del ciclo.");
    }
}
