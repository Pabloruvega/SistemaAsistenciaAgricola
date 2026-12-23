using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.Policies;

namespace SAA.Application.Features.Lotes.Commands.EliminarLote;

public sealed class EliminarLoteHandler(
    ILoteRepositorio lotes,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<EliminarLoteCommand>
{
    public async Task Handle(EliminarLoteCommand command, CancellationToken ct)
    {
        var lote = await lotes.ObtenerActivoPorIdAsync(command.LoteId, ct);
        if (lote is null || !PoliticaAccesoLote.PuedeVer(command.Rol, lote, command.UsuarioId))
            throw new NotFoundException(nameof(Lote), command.LoteId);
        if (!PoliticaAccesoLote.PuedeEliminar(command.Rol, lote, command.UsuarioId))
            throw new ProhibidoException("Solo el propietario puede eliminar el lote.");

        var ahora = reloj.AhoraUtc;
        lote.Desactivar(ahora);

        // RNF13 nombra explícitamente la eliminación de lotes como acción crítica
        await auditoria.AgregarAsync(RegistroAuditoria.Crear(
            AccionAuditoria.LoteEliminado, command.UsuarioId, nameof(Lote), lote.Id, ahora,
            DetallesAuditoria.Json(new { nombre = lote.Nombre, hectareas = lote.SuperficieHectareas })), ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
