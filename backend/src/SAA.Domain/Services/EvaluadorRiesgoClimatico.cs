using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Services;

/// <summary>Un riesgo detectado: qué evento, qué día, el valor pronosticado y el umbral del cultivo que lo dispara.</summary>
public sealed record RiesgoClimatico(TipoEventoClimatico Evento, DateOnly Fecha, decimal ValorPronosticadoC, decimal UmbralC);

/// <summary>
/// Servicio de dominio: compara el pronóstico de un lote con los umbrales de su cultivo (RF12).
///   Helada:        mínima ≤ umbral de helada
///   Calor extremo: máxima ≥ umbral de calor
/// Un cultivo sin umbral no genera ese riesgo. No decide a quién avisar ni evita repetidos:
/// eso lo hace el caso de uso de monitoreo.
/// </summary>
public static class EvaluadorRiesgoClimatico
{
    public static IReadOnlyList<RiesgoClimatico> Evaluar(TipoCultivo cultivo, IEnumerable<PronosticoDiario> pronostico)
    {
        ArgumentNullException.ThrowIfNull(cultivo);
        ArgumentNullException.ThrowIfNull(pronostico);

        var riesgos = new List<RiesgoClimatico>();
        foreach (var dia in pronostico.OrderBy(d => d.Fecha))
        {
            if (cultivo.UmbralHeladaC is { } helada && dia.MinimaC <= helada)
                riesgos.Add(new RiesgoClimatico(TipoEventoClimatico.Helada, dia.Fecha, dia.MinimaC, helada));
            if (cultivo.UmbralCalorC is { } calor && dia.MaximaC >= calor)
                riesgos.Add(new RiesgoClimatico(TipoEventoClimatico.CalorExtremo, dia.Fecha, dia.MaximaC, calor));
        }
        return riesgos;
    }
}
