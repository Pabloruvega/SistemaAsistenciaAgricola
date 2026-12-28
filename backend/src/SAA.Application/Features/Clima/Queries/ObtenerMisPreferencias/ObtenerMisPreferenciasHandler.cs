using MediatR;
using SAA.Application.Features.Clima.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Clima.Queries.ObtenerMisPreferencias;

/// <summary>Completa con "activado" los tipos de alerta que el usuario nunca configuró.</summary>
public sealed class ObtenerMisPreferenciasHandler(IPreferenciaAlertaRepositorio preferencias)
    : IRequestHandler<ObtenerMisPreferenciasQuery, IReadOnlyList<PreferenciaAlertaDto>>
{
    public async Task<IReadOnlyList<PreferenciaAlertaDto>> Handle(ObtenerMisPreferenciasQuery query, CancellationToken ct)
    {
        var guardadas = await preferencias.ListarDeUsuarioAsync(query.UsuarioId, ct);
        return Enum.GetValues<TipoEventoClimatico>()
            .Select(e => new PreferenciaAlertaDto(e, TextosClima.Nombre(e),
                PreferenciaAlerta.RecibeEmail(guardadas, e), PreferenciaAlerta.RecibePush(guardadas, e)))
            .ToList();
    }
}
