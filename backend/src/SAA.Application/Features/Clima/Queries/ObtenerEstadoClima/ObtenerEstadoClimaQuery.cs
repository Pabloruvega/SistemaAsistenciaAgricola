using MediatR;
using SAA.Application.Features.Clima.Common;

namespace SAA.Application.Features.Clima.Queries.ObtenerEstadoClima;

/// <summary>Si el monitoreo climático está funcionando (RNF21). Lo puede consultar cualquier usuario autenticado.</summary>
public sealed record ObtenerEstadoClimaQuery : IRequest<EstadoServicioClima>;
