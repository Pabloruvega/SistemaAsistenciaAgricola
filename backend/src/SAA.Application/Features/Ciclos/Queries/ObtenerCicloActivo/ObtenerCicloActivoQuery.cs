using MediatR;
using SAA.Application.Features.Ciclos.Common;

namespace SAA.Application.Features.Ciclos.Queries.ObtenerCicloActivo;

/// <summary>Ciclo activo del lote, o null si no tiene (la API responde 204).</summary>
public sealed record ObtenerCicloActivoQuery(int UsuarioId, string Rol, int LoteId) : IRequest<CicloDto?>;
