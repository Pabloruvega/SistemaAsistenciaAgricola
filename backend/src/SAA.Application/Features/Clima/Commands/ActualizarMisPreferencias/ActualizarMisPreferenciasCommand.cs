using MediatR;
using SAA.Application.Features.Clima.Common;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Clima.Commands.ActualizarMisPreferencias;

/// <summary>Guarda las preferencias del usuario autenticado. Los tipos que no vienen no se tocan.</summary>
public sealed record ActualizarMisPreferenciasCommand(int UsuarioId, IReadOnlyList<CambioPreferencia> Preferencias)
    : IRequest<IReadOnlyList<PreferenciaAlertaDto>>;

public sealed record CambioPreferencia(TipoEventoClimatico Evento, bool Email, bool Push);
