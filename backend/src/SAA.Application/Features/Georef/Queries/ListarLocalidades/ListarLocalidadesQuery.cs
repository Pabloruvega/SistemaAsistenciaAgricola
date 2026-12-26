using MediatR;
using SAA.Application.Contracts.Infrastructure;

namespace SAA.Application.Features.Georef.Queries.ListarLocalidades;

/// <summary>Localidades de un departamento, para elegir de una lista en lugar de escribirla.</summary>
public sealed record ListarLocalidadesQuery(string DepartamentoId) : IRequest<IReadOnlyList<EntidadGeoref>>;
