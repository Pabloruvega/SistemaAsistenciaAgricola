using MediatR;
using SAA.Application.Features.Clima.Common;

namespace SAA.Application.Features.Clima.Queries.ObtenerMisPreferencias;

/// <summary>Preferencias de alertas del usuario autenticado: siempre una fila por tipo de alerta (HU-13).</summary>
public sealed record ObtenerMisPreferenciasQuery(int UsuarioId) : IRequest<IReadOnlyList<PreferenciaAlertaDto>>;
