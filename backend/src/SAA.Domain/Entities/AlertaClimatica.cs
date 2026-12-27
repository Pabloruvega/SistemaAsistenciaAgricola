using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Services;

namespace SAA.Domain.Entities;

/// <summary>
/// Alerta climática de un lote (tabla alerta_climatica, RF12). La genera el monitoreo periódico cuando el
/// pronóstico supera un umbral. Guarda la acción recomendada, el proveedor del pronóstico y un snapshot
/// meteorológico del día (JSON) para auditoría: lo que se vio en el momento de la detección no cambia
/// aunque el pronóstico se actualice después.
///
/// Reglas:
///  - Una sola alerta por ciclo, evento y día pronosticado: el monitoreo corre cada 30 minutos y no debe
///    repetir el aviso (lo controla el caso de uso y un índice único en la base).
///  - Los indicadores de envío por canal registran cuándo salió el email y, en la Fase 6, la notificación push.
/// </summary>
public class AlertaClimatica : BaseEntity
{
    public int LoteId { get; private set; }
    public int CicloId { get; private set; }
    public TipoEventoClimatico Evento { get; private set; }
    public DateOnly FechaEvento { get; private set; }

    /// <summary>°C (helada, calor), mm (lluvia) o km/h (viento), según el evento.</summary>
    public decimal ValorPronosticado { get; private set; }
    public decimal Umbral { get; private set; }

    public string AccionRecomendada { get; private set; } = string.Empty;
    public string Proveedor { get; private set; } = string.Empty;
    public string SnapshotMeteorologico { get; private set; } = "{}";
    public DateTimeOffset DetectadaEn { get; private set; }
    public DateTimeOffset? EmailEnviadoEn { get; private set; }
    public DateTimeOffset? PushEnviadoEn { get; private set; }

    private AlertaClimatica() { } // requerido por EF Core

    public static AlertaClimatica Crear(int loteId, int cicloId, RiesgoClimatico riesgo, string proveedor,
        string snapshotJson, DateTimeOffset ahora)
    {
        ArgumentNullException.ThrowIfNull(riesgo);
        if (loteId <= 0 || cicloId <= 0)
            throw new DomainRuleException("La alerta debe pertenecer a un lote y a un ciclo.");
        if (string.IsNullOrWhiteSpace(proveedor))
            throw new DomainRuleException("La alerta debe indicar el proveedor del pronóstico.");

        return new AlertaClimatica
        {
            LoteId = loteId,
            CicloId = cicloId,
            Evento = riesgo.Evento,
            FechaEvento = riesgo.Fecha,
            ValorPronosticado = riesgo.ValorPronosticado,
            Umbral = riesgo.Umbral,
            AccionRecomendada = AccionesRecomendadas.Para(riesgo.Evento),
            Proveedor = proveedor.Trim(),
            SnapshotMeteorologico = string.IsNullOrWhiteSpace(snapshotJson) ? "{}" : snapshotJson,
            DetectadaEn = ahora
        };
    }

    public void MarcarEmailEnviado(DateTimeOffset ahora) => EmailEnviadoEn ??= ahora;
}
