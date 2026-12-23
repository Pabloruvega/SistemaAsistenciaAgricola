using SAA.Domain.Exceptions;

namespace SAA.Domain.ValueObjects;

/// <summary>
/// Un punto georreferenciado en grados decimales (WGS 84, SRID 4326), el sistema que usan
/// el GPS, Leaflet y PostGIS. Latitud: -90 a 90 (negativa al sur). Longitud: -180 a 180 (negativa al oeste).
/// En San Juan, por ejemplo, la latitud ronda -31 y la longitud -68.
/// </summary>
public sealed class Coordenada : ValueObject
{
    public double Latitud { get; }
    public double Longitud { get; }

    private Coordenada(double latitud, double longitud)
    {
        Latitud = latitud;
        Longitud = longitud;
    }

    public static Coordenada Crear(double latitud, double longitud)
    {
        if (double.IsNaN(latitud) || latitud < -90 || latitud > 90)
            throw new DomainRuleException("La latitud debe estar entre -90 y 90 grados.");
        if (double.IsNaN(longitud) || longitud < -180 || longitud > 180)
            throw new DomainRuleException("La longitud debe estar entre -180 y 180 grados.");
        return new Coordenada(latitud, longitud);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Latitud;
        yield return Longitud;
    }

    public override string ToString() => $"({Latitud}, {Longitud})";
}
