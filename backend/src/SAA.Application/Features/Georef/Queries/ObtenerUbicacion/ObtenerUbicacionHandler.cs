using MediatR;
using SAA.Application.Contracts.Infrastructure;

namespace SAA.Application.Features.Georef.Queries.ObtenerUbicacion;

public sealed class ObtenerUbicacionHandler(IGeorefService georef) : IRequestHandler<ObtenerUbicacionQuery, UbicacionGeoref>
{
    public Task<UbicacionGeoref> Handle(ObtenerUbicacionQuery query, CancellationToken ct) =>
        georef.ObtenerUbicacionAsync(query.Latitud, query.Longitud, ct);
}
