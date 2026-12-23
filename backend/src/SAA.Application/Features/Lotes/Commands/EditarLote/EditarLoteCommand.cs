using MediatR;
using SAA.Application.Features.Lotes.Common;

namespace SAA.Application.Features.Lotes.Commands.EditarLote;

/// <summary>
/// RF06 / HU-06: modificar nombre, perímetro y ubicación (reemplazo completo, como un PUT).
/// Si el perímetro cambia, la superficie se recalcula sola.
/// </summary>
public sealed record EditarLoteCommand(
    int UsuarioId,
    string Rol,
    int LoteId,
    string Nombre,
    IReadOnlyList<PuntoDto> Perimetro,
    UbicacionDto? Ubicacion = null)
    : IRequest<LoteDto>;
