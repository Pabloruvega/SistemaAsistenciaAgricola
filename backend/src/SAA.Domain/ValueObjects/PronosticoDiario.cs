using SAA.Domain.Exceptions;

namespace SAA.Domain.ValueObjects;

/// <summary>
/// Pronóstico de un día para un punto: mínima y máxima del aire a 2 m (°C), lluvia acumulada del día (mm)
/// y ráfaga máxima (km/h). Lluvia y ráfaga son opcionales: un proveedor puede no darlas.
/// Lo arma el adaptador del proveedor (Open-Meteo u OpenWeatherMap); el dominio no sabe de dónde viene.
/// </summary>
public sealed record PronosticoDiario
{
    public DateOnly Fecha { get; }
    public decimal MinimaC { get; }
    public decimal MaximaC { get; }
    public decimal? PrecipitacionMm { get; }
    public decimal? RafagaMaximaKmh { get; }

    public PronosticoDiario(DateOnly fecha, decimal minimaC, decimal maximaC,
        decimal? precipitacionMm = null, decimal? rafagaMaximaKmh = null)
    {
        if (minimaC > maximaC)
            throw new DomainRuleException("La temperatura mínima no puede ser mayor que la máxima.");
        if (precipitacionMm < 0)
            throw new DomainRuleException("La precipitación no puede ser negativa.");
        if (rafagaMaximaKmh < 0)
            throw new DomainRuleException("La ráfaga no puede ser negativa.");
        Fecha = fecha;
        MinimaC = minimaC;
        MaximaC = maximaC;
        PrecipitacionMm = precipitacionMm;
        RafagaMaximaKmh = rafagaMaximaKmh;
    }
}
