namespace SAA.Application.Contracts.Infrastructure;

/// <summary>
/// Puerto hacia Georef (Servicio de Normalización de Datos Geográficos de Argentina).
/// Si el servicio no responde, la implementación lanza ServicioExternoNoDisponibleException (C08).
/// </summary>
public interface IGeorefService
{
    /// <summary>Provincia, departamento y municipio que contienen el punto (georreferencia inversa).</summary>
    Task<UbicacionGeoref> ObtenerUbicacionAsync(double latitud, double longitud, CancellationToken ct = default);

    /// <summary>Localidades de un departamento, ordenadas por nombre.</summary>
    Task<IReadOnlyList<EntidadGeoref>> ListarLocalidadesAsync(string departamentoId, CancellationToken ct = default);
}

/// <summary>Una unidad territorial: código oficial (INDEC) y nombre.</summary>
public sealed record EntidadGeoref(string Id, string Nombre);

/// <summary>
/// Resultado de la ubicación. Cualquier nivel puede faltar: por ejemplo, el municipio no existe
/// si el punto está fuera de un área municipal (frecuente en zonas rurales).
/// </summary>
public sealed record UbicacionGeoref(EntidadGeoref? Provincia, EntidadGeoref? Departamento, EntidadGeoref? Municipio);
