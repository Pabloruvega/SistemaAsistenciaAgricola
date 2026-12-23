using System.Globalization;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Persistence.Configurations;

/// <summary>
/// Traduce entre el Value Object del dominio (Perimetro) y la geometría de PostGIS (Polygon de
/// NetTopologySuite, SRID 4326). Es el único lugar del sistema que conoce las dos representaciones:
/// el dominio no depende de ninguna librería geográfica.
///
/// Ojo con el orden: en geometría X es la longitud e Y la latitud (al revés de como se suele decir).
/// </summary>
public static class ConversionPerimetro
{
    public const int Srid = 4326; // WGS 84, el sistema del GPS y de Leaflet

    private static readonly GeometryFactory Fabrica =
        NtsGeometryServices.Instance.CreateGeometryFactory(srid: Srid);

    public static Polygon APolygon(Perimetro perimetro)
    {
        // El anillo de un polígono tiene que cerrarse: el último punto repite el primero
        var coordenadas = perimetro.Vertices
            .Append(perimetro.Vertices[0])
            .Select(v => new Coordinate(v.Longitud, v.Latitud))
            .ToArray();
        return Fabrica.CreatePolygon(coordenadas);
    }

    public static Perimetro APerimetro(Polygon poligono) =>
        Perimetro.Crear(poligono.ExteriorRing.Coordinates.Select(c => Coordenada.Crear(c.Y, c.X)));

    /// <summary>Texto WKT para pasarle a PostGIS: POLYGON((lon lat, lon lat, ...)).</summary>
    public static string AWkt(Perimetro perimetro)
    {
        var puntos = perimetro.Vertices.Append(perimetro.Vertices[0])
            .Select(v => string.Create(CultureInfo.InvariantCulture, $"{v.Longitud:R} {v.Latitud:R}"));
        return $"POLYGON(({string.Join(", ", puntos)}))";
    }
}
