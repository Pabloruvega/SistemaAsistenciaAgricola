using SAA.Domain.Exceptions;

namespace SAA.Domain.ValueObjects;

/// <summary>
/// Pronóstico de un día para un punto: mínima y máxima del aire a 2 m, en °C.
/// Lo arma el adaptador del proveedor (Open-Meteo u OpenWeatherMap); el dominio no sabe de dónde viene.
/// </summary>
public sealed record PronosticoDiario
{
    public DateOnly Fecha { get; }
    public decimal MinimaC { get; }
    public decimal MaximaC { get; }

    public PronosticoDiario(DateOnly fecha, decimal minimaC, decimal maximaC)
    {
        if (minimaC > maximaC)
            throw new DomainRuleException("La temperatura mínima no puede ser mayor que la máxima.");
        Fecha = fecha;
        MinimaC = minimaC;
        MaximaC = maximaC;
    }
}
