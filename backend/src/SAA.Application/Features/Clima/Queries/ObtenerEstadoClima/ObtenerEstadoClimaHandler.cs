using MediatR;
using SAA.Application.Features.Clima.Common;

namespace SAA.Application.Features.Clima.Queries.ObtenerEstadoClima;

public sealed class ObtenerEstadoClimaHandler(SeguimientoServicioClima seguimiento)
    : IRequestHandler<ObtenerEstadoClimaQuery, EstadoServicioClima>
{
    public Task<EstadoServicioClima> Handle(ObtenerEstadoClimaQuery query, CancellationToken ct) =>
        Task.FromResult(seguimiento.Estado);
}
