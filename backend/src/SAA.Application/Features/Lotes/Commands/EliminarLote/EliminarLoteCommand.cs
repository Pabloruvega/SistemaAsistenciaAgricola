using MediatR;

namespace SAA.Application.Features.Lotes.Commands.EliminarLote;

/// <summary>
/// RF07 / HU-07: el propietario elimina un lote (borrado lógico). La confirmación explícita
/// (RNF16) la pide el frontend antes de llamar.
/// </summary>
public sealed record EliminarLoteCommand(int UsuarioId, string Rol, int LoteId) : IRequest;
