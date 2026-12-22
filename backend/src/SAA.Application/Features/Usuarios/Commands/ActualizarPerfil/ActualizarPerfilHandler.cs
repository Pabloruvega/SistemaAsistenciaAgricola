using MediatR;
using SAA.Application.Features.Usuarios.Common;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Usuarios.Commands.ActualizarPerfil;

public sealed class ActualizarPerfilHandler(IUsuarioRepositorio usuarios, IUnitOfWork unitOfWork)
    : IRequestHandler<ActualizarPerfilCommand, UsuarioDto>
{
    public async Task<UsuarioDto> Handle(ActualizarPerfilCommand command, CancellationToken ct)
    {
        var usuario = await usuarios.ObtenerPorIdAsync(command.UsuarioId, ct)
            ?? throw new NotFoundException(nameof(Usuario), command.UsuarioId);

        usuario.CambiarNombre(command.NombreCompleto);
        await unitOfWork.SaveChangesAsync(ct);

        return UsuarioDto.Desde(usuario, usuario.Rol?.Nombre ?? string.Empty);
    }
}
