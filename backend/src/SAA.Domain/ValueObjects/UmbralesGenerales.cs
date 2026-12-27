using SAA.Domain.Exceptions;

namespace SAA.Domain.ValueObjects;

/// <summary>
/// Umbrales de lluvia intensa y viento fuerte, iguales para todos los cultivos (Fase 4).
///
/// PROVISORIOS Y SIN FUENTE: el SMN alerta con umbrales que cambian según la región y no encontré una tabla
/// publicada. 30 mm por día y 60 km/h de ráfaga son valores de referencia elegidos para el MVP; conviene
/// que los valide un meteorólogo o un agrónomo para la zona de cada lote.
/// </summary>
public sealed record UmbralesGenerales
{
    public decimal LluviaIntensaMm { get; }
    public decimal VientoFuerteKmh { get; }

    public static readonly UmbralesGenerales Provisorios = new(30m, 60m);

    public UmbralesGenerales(decimal lluviaIntensaMm, decimal vientoFuerteKmh)
    {
        if (lluviaIntensaMm <= 0) throw new DomainRuleException("El umbral de lluvia debe ser mayor que cero.");
        if (vientoFuerteKmh <= 0) throw new DomainRuleException("El umbral de viento debe ser mayor que cero.");
        LluviaIntensaMm = lluviaIntensaMm;
        VientoFuerteKmh = vientoFuerteKmh;
    }
}
