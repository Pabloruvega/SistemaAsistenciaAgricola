using MediatR;
using SAA.Application.Features.Lotes.Common;

namespace SAA.Application.Features.Lotes.Queries.ObtenerLote;

public sealed record ObtenerLoteQuery(int UsuarioId, string Rol, int LoteId) : IRequest<LoteDto>;
