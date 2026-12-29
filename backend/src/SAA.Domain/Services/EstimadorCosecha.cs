namespace SAA.Domain.Services;

/// <summary>
/// RF16 / HU-16: fecha estimada de cosecha = siembra + ciclo vegetativo, corregida por la temperatura
/// desde la siembra.
///
/// Criterio (ajuste simple, propio; va al TFT como simplificación):
///   - Se toma la velocidad de desarrollo proporcional a la temperatura media diaria (temperatura base 0 °C).
///   - r = media observada desde la siembra / media normal de las mismas fechas (promedio de años anteriores).
///   - De los n días transcurridos con datos, el cultivo "avanzó" n × r días: la cosecha se corre n × (1 − r) días
///     (positivo = más tarde, porque hizo más frío; negativo = antes, porque hizo más calor).
///   - La corrección no supera la variación en días del cultivo o la variedad, que viene del catálogo con fuente:
///     el clima mueve la fecha dentro del rango que ya se conocía, nunca fuera.
///   - Con menos de 7 días de datos no se corrige.
/// Los modelos agronómicos usan grados-día con una temperatura base por cultivo; acá se evitó porque esos
/// parámetros no están en el catálogo.
/// </summary>
public static class EstimadorCosecha
{
    /// <summary>SUPUESTO: con menos días la media es poco representativa. Ajustable.</summary>
    public const int DiasMinimosConDatos = 7;

    public static EstimacionCosecha Estimar(
        DateOnly fechaSiembra,
        int cicloDias,
        int variacionDias,
        IReadOnlyList<TemperaturaMediaDiaria> observadas,
        IReadOnlyDictionary<DateOnly, decimal> normales)
    {
        ArgumentNullException.ThrowIfNull(observadas);
        ArgumentNullException.ThrowIfNull(normales);
        var fechaBase = fechaSiembra.AddDays(cicloDias);

        var pares = observadas
            .Where(o => o.Fecha >= fechaSiembra && o.Fecha < fechaBase && normales.ContainsKey(o.Fecha))
            .Select(o => (Observada: o.MediaC, Normal: normales[o.Fecha]))
            .ToList();
        if (pares.Count < DiasMinimosConDatos)
            return new EstimacionCosecha(fechaBase, fechaBase, variacionDias, 0, null, null, pares.Count, ResultadoAjusteCosecha.PocosDatos);

        var mediaObservada = pares.Average(p => p.Observada);
        var mediaNormal = pares.Average(p => p.Normal);
        // Con medias normales cercanas a 0 °C el cociente no tiene sentido (y podría dividir por cero)
        if (mediaNormal < 1m)
            return new EstimacionCosecha(fechaBase, fechaBase, variacionDias, 0, Math.Round(mediaObservada, 1), Math.Round(mediaNormal, 1),
                pares.Count, ResultadoAjusteCosecha.SinReferencia);

        var r = mediaObservada / mediaNormal;
        var ajuste = (int)Math.Round(pares.Count * (1m - r), MidpointRounding.AwayFromZero);
        ajuste = Math.Clamp(ajuste, -variacionDias, variacionDias);

        return new EstimacionCosecha(fechaBase, fechaBase.AddDays(ajuste), variacionDias, ajuste,
            Math.Round(mediaObservada, 1), Math.Round(mediaNormal, 1), pares.Count, ResultadoAjusteCosecha.Ajustada);
    }
}

public sealed record TemperaturaMediaDiaria(DateOnly Fecha, decimal MediaC);

/// <summary>AjusteDias: positivo = más tarde. Las temperaturas en °C; null si no se pudieron comparar.</summary>
public sealed record EstimacionCosecha(
    DateOnly FechaBase,
    DateOnly FechaEstimada,
    int VariacionDias,
    int AjusteDias,
    decimal? TemperaturaMediaC,
    decimal? TemperaturaNormalC,
    int DiasConDatos,
    ResultadoAjusteCosecha Resultado);

public enum ResultadoAjusteCosecha
{
    /// <summary>Se comparó la temperatura (la corrección puede ser 0).</summary>
    Ajustada,
    /// <summary>Menos de DiasMinimosConDatos días desde la siembra con datos.</summary>
    PocosDatos,
    /// <summary>La media normal es demasiado baja para comparar.</summary>
    SinReferencia
}
