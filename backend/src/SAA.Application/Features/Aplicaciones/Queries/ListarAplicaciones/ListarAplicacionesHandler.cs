using MediatR;
using SAA.Application.Features.Aplicaciones.Common;
using SAA.Application.Features.Ciclos.Common;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Aplicaciones.Queries.ListarAplicaciones;

public sealed class ListarAplicacionesHandler(
    ILoteRepositorio lotes,
    ICicloProductivoRepositorio ciclos,
    IAplicacionRepositorio aplicaciones,
    IProductoCatalogoRepositorio productos,
    IUsuarioRepositorio usuarios)
    : IRequestHandler<ListarAplicacionesQuery, IReadOnlyList<AplicacionDto>>
{
    public async Task<IReadOnlyList<AplicacionDto>> Handle(ListarAplicacionesQuery query, CancellationToken ct)
    {
        var lote = await ContextoCiclo.ObtenerLoteAsync(lotes, query.LoteId, query.UsuarioId, query.Rol, paraEditar: false, ct);
        var ciclo = await ciclos.ObtenerActivoDeLoteAsync(lote.Id, ct)
            ?? throw new NotFoundException(nameof(CicloProductivo), lote.Id);
        var lista = await aplicaciones.ListarDeCicloAsync(ciclo.Id, ct);
        return await MapeoAplicacion.ADtosAsync(lista, productos, usuarios, ct);
    }
}
