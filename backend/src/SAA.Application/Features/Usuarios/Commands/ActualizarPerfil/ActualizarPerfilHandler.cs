using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Usuarios.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Usuarios.Commands.ActualizarPerfil;

public sealed class ActualizarPerfilHandler(
    IUsuarioRepositorio usuarios,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ActualizarPerfilCommand, UsuarioDto>
{
    public async Task<UsuarioDto> Handle(ActualizarPerfilCommand command, CancellationToken ct)
    {
        var usuario = await usuarios.ObtenerPorIdAsync(command.UsuarioId, ct)
            ?? throw new NotFoundException(nameof(Usuario), command.UsuarioId);

        var nombreAnterior = usuario.NombreCompleto;
        usuario.CambiarNombre(command.NombreCompleto);

        if (usuario.NombreCompleto != nombreAnterior) // sin cambios reales, no se registra nada
            await auditoria.AgregarAsync(RegistroAuditoria.Crear(
                AccionAuditoria.PerfilActualizado, usuario.Id, nameof(Usuario), usuario.Id, reloj.AhoraUtc,
                DetallesAuditoria.Json(new { nombreAnterior, nombreNuevo = usuario.NombreCompleto })), ct);

        await unitOfWork.SaveChangesAsync(ct);

        return UsuarioDto.Desde(usuario, usuario.Rol?.Nombre ?? string.Empty);
    }
}
