using MediatR;
using SAA.Application.Features.Lotes.Common;

namespace SAA.Application.Features.Lotes.Commands.CrearLote;

/// <summary>
/// RF05 / HU-05: crear un lote marcando su perímetro. UsuarioId y Rol los pone el controller
/// desde el token. La superficie no viaja en la request: la calcula el servidor.
/// </summary>
public sealed record CrearLoteCommand(
    int UsuarioId,
    string Rol,
    string Nombre,
    IReadOnlyList<PuntoDto> Perimetro,
    UbicacionDto? Ubicacion = null)
    : IRequest<LoteDto>;
