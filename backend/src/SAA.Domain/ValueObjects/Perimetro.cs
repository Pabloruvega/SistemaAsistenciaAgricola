using SAA.Domain.Exceptions;

namespace SAA.Domain.ValueObjects;

/// <summary>
/// Perímetro de un lote: los vértices del polígono en orden, SIN repetir el primero al final
/// (el cierre es implícito). Es un Value Object: inmutable y válido desde que se crea.
///
/// HU-05: "si el perímetro es inválido (líneas cruzadas), el sistema alerta al usuario y solicita corrección".
/// La regla vive acá, en el dominio, y no depende de ninguna librería geográfica: la persistencia
/// lo convierte a Polygon (NetTopologySuite / PostGIS) recién al guardar.
/// </summary>
public sealed class Perimetro : ValueObject
{
    public const int MinimoVertices = 3;

    /// <summary>
    /// SUPUESTO: límite para evitar polígonos desproporcionados (un lote se marca con decenas de puntos).
    /// El TFT no lo define; ajustar si hace falta.
    /// </summary>
    public const int MaximoVertices = 500;

    private readonly Coordenada[] _vertices;
    public IReadOnlyList<Coordenada> Vertices => _vertices;

    private Perimetro(Coordenada[] vertices) => _vertices = vertices;

    public static Perimetro Crear(IEnumerable<Coordenada> vertices)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        var lista = vertices.ToList();

        // Si viene cerrado (último == primero), se quita el punto repetido
        if (lista.Count > 1 && lista[0] == lista[^1])
            lista.RemoveAt(lista.Count - 1);

        // Puntos consecutivos iguales (doble clic en el mapa) no aportan nada
        lista = lista.Where((c, i) => i == 0 || c != lista[i - 1]).ToList();

        if (lista.Count < MinimoVertices)
            throw new DomainRuleException($"El perímetro necesita al menos {MinimoVertices} puntos distintos.");
        if (lista.Count > MaximoVertices)
            throw new DomainRuleException($"El perímetro no puede tener más de {MaximoVertices} puntos.");
        if (lista.Distinct().Count() != lista.Count)
            throw new DomainRuleException("El perímetro no puede pasar dos veces por el mismo punto.");
        if (AreaPlanaAbsoluta(lista) < 1e-12)
            throw new DomainRuleException("Los puntos del perímetro están alineados: no encierran ninguna superficie.");
        if (TieneLadosCruzados(lista))
            throw new DomainRuleException("El perímetro es inválido: tiene líneas cruzadas. Corregí la posición de los puntos.");

        return new Perimetro(lista.ToArray());
    }

    public static Perimetro Crear(IEnumerable<(double Latitud, double Longitud)> puntos) =>
        Crear(puntos.Select(p => Coordenada.Crear(p.Latitud, p.Longitud)));

    /// <summary>
    /// Punto representativo del lote para pedir el pronóstico (Fase 4): el promedio de los vértices.
    /// Para un lote agrícola (cientos de metros) la diferencia con el centroide exacto es despreciable
    /// frente a la resolución de los modelos meteorológicos (kilómetros).
    /// </summary>
    public Coordenada Centro() =>
        Coordenada.Crear(_vertices.Average(v => v.Latitud), _vertices.Average(v => v.Longitud));

    /// <summary>
    /// Fórmula del área de Gauss (shoelace) sobre grados: sirve SOLO para detectar puntos alineados.
    /// La superficie real en hectáreas la calcula PostGIS con ST_Area sobre geography (RNF03).
    /// </summary>
    private static double AreaPlanaAbsoluta(IReadOnlyList<Coordenada> v)
    {
        double suma = 0;
        for (var i = 0; i < v.Count; i++)
        {
            var a = v[i];
            var b = v[(i + 1) % v.Count];
            suma += a.Longitud * b.Latitud - b.Longitud * a.Latitud;
        }
        return Math.Abs(suma) / 2;
    }

    /// <summary>
    /// Un polígono es simple si ningún lado se cruza o se toca con otro que no sea su vecino.
    /// Se compara cada par de lados no adyacentes (O(n²): con hasta 500 puntos es instantáneo).
    /// </summary>
    private static bool TieneLadosCruzados(IReadOnlyList<Coordenada> v)
    {
        var n = v.Count;
        for (var i = 0; i < n; i++)
        {
            var (a1, a2) = (v[i], v[(i + 1) % n]);
            for (var j = i + 1; j < n; j++)
            {
                // Lados vecinos comparten un vértice: no cuentan como cruce
                if (j == i + 1 || (i == 0 && j == n - 1)) continue;
                var (b1, b2) = (v[j], v[(j + 1) % n]);
                if (SeIntersectan(a1, a2, b1, b2)) return true;
            }
        }
        return false;
    }

    private static bool SeIntersectan(Coordenada p1, Coordenada p2, Coordenada q1, Coordenada q2)
    {
        var d1 = Orientacion(q1, q2, p1);
        var d2 = Orientacion(q1, q2, p2);
        var d3 = Orientacion(p1, p2, q1);
        var d4 = Orientacion(p1, p2, q2);

        if (((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0)))
            return true; // se cruzan en un punto interior

        // Casos de contacto: un extremo apoyado sobre el otro lado
        return (d1 == 0 && EnSegmento(q1, q2, p1))
            || (d2 == 0 && EnSegmento(q1, q2, p2))
            || (d3 == 0 && EnSegmento(p1, p2, q1))
            || (d4 == 0 && EnSegmento(p1, p2, q2));
    }

    /// <summary>Signo del producto vectorial: &gt; 0 giro a la izquierda, &lt; 0 a la derecha, 0 alineados.</summary>
    private static double Orientacion(Coordenada a, Coordenada b, Coordenada c) =>
        (b.Longitud - a.Longitud) * (c.Latitud - a.Latitud) - (b.Latitud - a.Latitud) * (c.Longitud - a.Longitud);

    private static bool EnSegmento(Coordenada a, Coordenada b, Coordenada p) =>
        p.Longitud >= Math.Min(a.Longitud, b.Longitud) && p.Longitud <= Math.Max(a.Longitud, b.Longitud)
        && p.Latitud >= Math.Min(a.Latitud, b.Latitud) && p.Latitud <= Math.Max(a.Latitud, b.Latitud);

    protected override IEnumerable<object?> GetEqualityComponents() => _vertices;
}
