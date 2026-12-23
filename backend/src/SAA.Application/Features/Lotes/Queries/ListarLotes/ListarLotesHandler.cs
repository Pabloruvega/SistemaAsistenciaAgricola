using MediatR;
using SAA.Application.Features.Lotes.Common;
using SAA.Domain.Constants;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Lotes.Queries.ListarLotes;

public sealed class ListarLotesHandler(ILoteRepositorio lotes) : IRequestHandler<ListarLotesQuery, IReadOnlyList<LoteDto>>
{
    public async Task<IReadOnlyList<LoteDto>> Handle(ListarLotesQuery query, CancellationToken ct)
    {
        var lista = query.Rol is NombresRol.Administrador or NombresRol.SuperAdministrador
            ? await lotes.ListarActivosAsync(ct)
            : await lotes.ListarActivosDeUsuarioAsync(query.UsuarioId, ct);

        return lista.Select(l => LoteDto.Desde(l, query.UsuarioId, query.Rol)).ToList();
    }
}
