using MediatR;
using SAA.Application.Contracts.Infrastructure;

namespace SAA.Application.Features.Georef.Queries.ObtenerUbicacion;

/// <summary>Datos administrativos de un punto (el centro del lote que se está dibujando).</summary>
public sealed record ObtenerUbicacionQuery(double Latitud, double Longitud) : IRequest<UbicacionGeoref>;
