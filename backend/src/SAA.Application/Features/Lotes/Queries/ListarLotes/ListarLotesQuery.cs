using MediatR;
using SAA.Application.Features.Lotes.Common;

namespace SAA.Application.Features.Lotes.Queries.ListarLotes;

/// <summary>
/// RF08 / HU-08: lotes del usuario. El Administrador y el Super Administrador ven todos.
/// (Cultivo activo y estado del ciclo se suman en la fase 5, cuando existan los ciclos.)
/// </summary>
public sealed record ListarLotesQuery(int UsuarioId, string Rol) : IRequest<IReadOnlyList<LoteDto>>;
