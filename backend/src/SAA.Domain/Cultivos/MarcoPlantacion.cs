using SAA.Domain.Common;

namespace SAA.Domain.Cultivos;

/// <summary>
/// Value object con la geometría de la plantación. Todas las distancias se guardan en centímetros (RF09).
///
/// Decisión de diseño: la distancia entre surcos se mide de centro a centro y DELIMITA el ancho del bordo,
/// por lo que el ancho de bordo no es un dato independiente: se deriva de la distancia entre surcos.
/// </summary>
public sealed record MarcoPlantacion
{
    public decimal DistanciaEntreSurcosCm { get; }
    public decimal DistanciaEntrePlantasCm { get; }
    public int HilerasPorBordo { get; }

    /// <summary>Solo aplica si el riego es por goteo; con riego por surco vale 0.</summary>
    public int LineasCintaPorBordo { get; }

    /// <summary>El ancho del bordo queda delimitado por la distancia entre surcos.</summary>
    public decimal AnchoBordoCm => DistanciaEntreSurcosCm;

    public MarcoPlantacion(
        decimal distanciaEntreSurcosCm,
        decimal distanciaEntrePlantasCm,
        int hilerasPorBordo,
        int lineasCintaPorBordo)
    {
        if (distanciaEntreSurcosCm <= 0)
            throw new DomainException("La distancia entre surcos debe ser mayor que cero.");
        if (distanciaEntrePlantasCm <= 0)
            throw new DomainException("La distancia entre plantas debe ser mayor que cero.");
        if (hilerasPorBordo < 1)
            throw new DomainException("El bordo debe tener al menos una hilera de plantas.");
        if (lineasCintaPorBordo is < 0 or > 2)
            throw new DomainException("La cantidad de líneas de cinta por bordo debe ser 0, 1 o 2.");

        DistanciaEntreSurcosCm = distanciaEntreSurcosCm;
        DistanciaEntrePlantasCm = distanciaEntrePlantasCm;
        HilerasPorBordo = hilerasPorBordo;
        LineasCintaPorBordo = lineasCintaPorBordo;
    }
}
