using SAA.Domain.Entities;
using SAA.Domain.Policies;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Lotes.Common;

/// <summary>Un vértice del perímetro tal como viaja en la API: { "latitud": -31.5, "longitud": -68.5 }.</summary>
public sealed record PuntoDto(double Latitud, double Longitud);

/// <summary>Datos administrativos del lote (Georef o carga manual). Todos opcionales.</summary>
public sealed record UbicacionDto(
    string? ProvinciaCodigo = null,
    string? ProvinciaNombre = null,
    string? DepartamentoCodigo = null,
    string? DepartamentoNombre = null,
    string? MunicipioNombre = null,
    string? LocalidadNombre = null);

/// <summary>
/// Lote para el frontend. NivelAcceso, PuedeEditar y PuedeEliminar dependen de QUIÉN pregunta:
/// la pantalla los usa para mostrar u ocultar botones (la seguridad real la aplica el caso de uso).
/// </summary>
public sealed record LoteDto(
    int Id,
    string Nombre,
    IReadOnlyList<PuntoDto> Perimetro,
    decimal SuperficieHectareas,
    UbicacionDto Ubicacion,
    DateTimeOffset CreadoEn,
    DateTimeOffset ActualizadoEn,
    string? NivelAcceso,
    bool PuedeEditar,
    bool PuedeEliminar)
{
    public static LoteDto Desde(Lote lote, int usuarioId, string rol) => new(
        lote.Id,
        lote.Nombre,
        lote.Perimetro.Vertices.Select(v => new PuntoDto(v.Latitud, v.Longitud)).ToList(),
        lote.SuperficieHectareas,
        new UbicacionDto(lote.ProvinciaCodigo, lote.ProvinciaNombre, lote.DepartamentoCodigo,
            lote.DepartamentoNombre, lote.MunicipioNombre, lote.LocalidadNombre),
        lote.CreadoEn,
        lote.ActualizadoEn,
        lote.AccesoDe(usuarioId)?.Nivel.ToString(),
        PoliticaAccesoLote.PuedeEditar(rol, lote, usuarioId),
        PoliticaAccesoLote.PuedeEliminar(rol, lote, usuarioId));
}

internal static class MapeoLote
{
    public static Perimetro APerimetro(IEnumerable<PuntoDto> puntos) =>
        Perimetro.Crear(puntos.Select(p => (p.Latitud, p.Longitud)));
}
