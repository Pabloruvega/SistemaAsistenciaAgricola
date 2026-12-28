using MediatR;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Clima.Common;
using SAA.Application.Features.Clima.Queries.ObtenerMisPreferencias;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Clima.Commands.ActualizarMisPreferencias;

/// <summary>Crea o modifica la fila de cada tipo de alerta enviado; devuelve las cuatro preferencias.</summary>
public sealed class ActualizarMisPreferenciasHandler(
    IPreferenciaAlertaRepositorio preferencias,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ActualizarMisPreferenciasCommand, IReadOnlyList<PreferenciaAlertaDto>>
{
    public async Task<IReadOnlyList<PreferenciaAlertaDto>> Handle(ActualizarMisPreferenciasCommand command, CancellationToken ct)
    {
        var guardadas = await preferencias.ListarDeUsuarioAsync(command.UsuarioId, ct);
        var ahora = reloj.AhoraUtc;
        foreach (var cambio in command.Preferencias)
        {
            var existente = guardadas.FirstOrDefault(p => p.Evento == cambio.Evento);
            if (existente is null)
                await preferencias.AgregarAsync(PreferenciaAlerta.Crear(command.UsuarioId, cambio.Evento, cambio.Email, cambio.Push, ahora), ct);
            else
                existente.Cambiar(cambio.Email, cambio.Push, ahora);
        }
        await unitOfWork.SaveChangesAsync(ct);

        return await new ObtenerMisPreferenciasHandler(preferencias).Handle(new ObtenerMisPreferenciasQuery(command.UsuarioId), ct);
    }
}
