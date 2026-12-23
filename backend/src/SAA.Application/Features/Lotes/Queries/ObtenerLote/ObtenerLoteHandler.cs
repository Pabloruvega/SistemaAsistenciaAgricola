using MediatR;
using SAA.Application.Features.Lotes.Common;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.Policies;

namespace SAA.Application.Features.Lotes.Queries.ObtenerLote;

public sealed class ObtenerLoteHandler(ILoteRepositorio lotes) : IRequestHandler<ObtenerLoteQuery, LoteDto>
{
    public async Task<LoteDto> Handle(ObtenerLoteQuery query, CancellationToken ct)
    {
        var lote = await lotes.ObtenerActivoPorIdAsync(query.LoteId, ct);
        if (lote is null || !PoliticaAccesoLote.PuedeVer(query.Rol, lote, query.UsuarioId))
            throw new NotFoundException(nameof(Lote), query.LoteId);
        return LoteDto.Desde(lote, query.UsuarioId, query.Rol);
    }
}
