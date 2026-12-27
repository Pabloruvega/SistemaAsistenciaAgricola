using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Services;

/// <summary>
/// Un riesgo detectado: qué evento, qué día, el valor pronosticado y el umbral que lo dispara.
/// Unidades: °C para helada y calor, mm para lluvia, km/h para viento.
/// </summary>
public sealed record RiesgoClimatico(TipoEventoClimatico Evento, DateOnly Fecha, decimal ValorPronosticado, decimal Umbral);

/// <summary>
/// Servicio de dominio: compara el pronóstico de un lote con los umbrales (RF12).
///   Helada:        mínima ≤ umbral de helada del cultivo
///   Calor extremo: máxima ≥ umbral de calor del cultivo
///   Lluvia intensa: lluvia del día ≥ umbral general
///   Viento fuerte:  ráfaga máxima ≥ umbral general
/// Sin cultivo (lote sin ciclo activo) o sin umbral, no se evalúan los riesgos del cultivo.
/// Un día sin dato de lluvia o ráfaga no genera esos riesgos. No decide a quién avisar ni evita
/// repetidos: eso lo hace el caso de uso de monitoreo.
/// </summary>
public static class EvaluadorRiesgoClimatico
{
    public static IReadOnlyList<RiesgoClimatico> Evaluar(
        TipoCultivo? cultivo, IEnumerable<PronosticoDiario> pronostico, UmbralesGenerales? generales = null)
    {
        ArgumentNullException.ThrowIfNull(pronostico);
        var g = generales ?? UmbralesGenerales.Provisorios;

        var riesgos = new List<RiesgoClimatico>();
        foreach (var dia in pronostico.OrderBy(d => d.Fecha))
        {
            if (cultivo?.UmbralHeladaC is { } helada && dia.MinimaC <= helada)
                riesgos.Add(new RiesgoClimatico(TipoEventoClimatico.Helada, dia.Fecha, dia.MinimaC, helada));
            if (cultivo?.UmbralCalorC is { } calor && dia.MaximaC >= calor)
                riesgos.Add(new RiesgoClimatico(TipoEventoClimatico.CalorExtremo, dia.Fecha, dia.MaximaC, calor));
            if (dia.PrecipitacionMm is { } lluvia && lluvia >= g.LluviaIntensaMm)
                riesgos.Add(new RiesgoClimatico(TipoEventoClimatico.LluviaIntensa, dia.Fecha, lluvia, g.LluviaIntensaMm));
            if (dia.RafagaMaximaKmh is { } rafaga && rafaga >= g.VientoFuerteKmh)
                riesgos.Add(new RiesgoClimatico(TipoEventoClimatico.VientoFuerte, dia.Fecha, rafaga, g.VientoFuerteKmh));
        }
        return riesgos;
    }
}
