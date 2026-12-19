using SAA.Domain.Exceptions;

namespace SAA.Domain.ValueObjects;

/// <summary>
/// Geometría de la plantación. Todas las distancias se expresan en centímetros (RF09).
///
/// Decisión de diseño: la distancia entre surcos se mide de centro a centro y DELIMITA el ancho
/// del bordo, por lo que el ancho de bordo no es un dato independiente: se deriva de ella.
/// Dos marcos con los mismos valores son el mismo marco (igualdad por valor).
/// </summary>
public sealed class MarcoPlantacion : ValueObject
{
    public decimal DistanciaEntreSurcosCm { get; }
    public decimal DistanciaEntrePlantasCm { get; }
    public int HilerasPorBordo { get; }

    /// <summary>Solo aplica si el riego es por goteo; con riego por surco vale 0.</summary>
    public int LineasCintaPorBordo { get; }

    /// <summary>El ancho del bordo queda delimitado por la distancia entre surcos.</summary>
    public decimal AnchoBordoCm => DistanciaEntreSurcosCm;

    private MarcoPlantacion(decimal distanciaEntreSurcosCm, decimal distanciaEntrePlantasCm,
        int hilerasPorBordo, int lineasCintaPorBordo)
    {
        DistanciaEntreSurcosCm = distanciaEntreSurcosCm;
        DistanciaEntrePlantasCm = distanciaEntrePlantasCm;
        HilerasPorBordo = hilerasPorBordo;
        LineasCintaPorBordo = lineasCintaPorBordo;
    }

    public static MarcoPlantacion Crear(decimal distanciaEntreSurcosCm, decimal distanciaEntrePlantasCm,
        int hilerasPorBordo, int lineasCintaPorBordo)
    {
        if (distanciaEntreSurcosCm <= 0)
            throw new DomainRuleException("La distancia entre surcos debe ser mayor que cero.");
        if (distanciaEntrePlantasCm <= 0)
            throw new DomainRuleException("La distancia entre plantas debe ser mayor que cero.");
        if (hilerasPorBordo < 1)
            throw new DomainRuleException("El bordo debe tener al menos una hilera de plantas.");
        if (lineasCintaPorBordo is < 0 or > 2)
            throw new DomainRuleException("La cantidad de líneas de cinta por bordo debe ser 0, 1 o 2.");

        return new MarcoPlantacion(distanciaEntreSurcosCm, distanciaEntrePlantasCm, hilerasPorBordo, lineasCintaPorBordo);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return DistanciaEntreSurcosCm;
        yield return DistanciaEntrePlantasCm;
        yield return HilerasPorBordo;
        yield return LineasCintaPorBordo;
    }
}
