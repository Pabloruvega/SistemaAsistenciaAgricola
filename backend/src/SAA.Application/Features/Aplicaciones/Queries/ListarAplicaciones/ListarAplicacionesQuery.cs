using MediatR;
using SAA.Application.Features.Aplicaciones.Common;

namespace SAA.Application.Features.Aplicaciones.Queries.ListarAplicaciones;

/// <summary>Aplicaciones del ciclo activo del lote. Las ve quien puede ver el lote. Sin ciclo activo → 404.</summary>
public sealed record ListarAplicacionesQuery(int UsuarioId, string Rol, int LoteId) : IRequest<IReadOnlyList<AplicacionDto>>;
