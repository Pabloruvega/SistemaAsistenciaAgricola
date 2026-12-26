using MediatR;
using SAA.Application.Contracts.Infrastructure;

namespace SAA.Application.Features.Georef.Queries.ListarLocalidades;

public sealed class ListarLocalidadesHandler(IGeorefService georef)
    : IRequestHandler<ListarLocalidadesQuery, IReadOnlyList<EntidadGeoref>>
{
    public Task<IReadOnlyList<EntidadGeoref>> Handle(ListarLocalidadesQuery query, CancellationToken ct) =>
        georef.ListarLocalidadesAsync(query.DepartamentoId, ct);
}
