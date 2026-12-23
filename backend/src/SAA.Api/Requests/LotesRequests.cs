using SAA.Application.Features.Lotes.Common;

namespace SAA.Api.Requests;

/// <summary>
/// Cuerpo para crear o editar un lote. Ejemplo:
/// { "nombre": "Lote Norte", "perimetro": [ { "latitud": -31.5, "longitud": -68.5 }, ... ],
///   "ubicacion": { "provinciaNombre": "San Juan" } }
/// No lleva la superficie: la calcula el servidor. Tampoco quién lo crea: sale del token.
/// </summary>
public sealed record GuardarLoteRequest(string Nombre, IReadOnlyList<PuntoDto> Perimetro, UbicacionDto? Ubicacion = null);
