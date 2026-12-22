using MediatR;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Usuarios.Commands.CambiarContrasena;

/// <summary>HU-04: "si la contraseña actual ingresada es incorrecta, el sistema muestra error y no aplica cambios".</summary>
public sealed class CambiarContrasenaHandler(IUsuarioRepositorio usuarios, IPasswordHasher hasher, IUnitOfWork unitOfWork)
    : IRequestHandler<CambiarContrasenaCommand>
{
    public async Task Handle(CambiarContrasenaCommand command, CancellationToken ct)
    {
        var usuario = await usuarios.ObtenerPorIdAsync(command.UsuarioId, ct)
            ?? throw new NotFoundException(nameof(Usuario), command.UsuarioId);

        if (!hasher.Verificar(command.ContrasenaActual, usuario.HashContrasena))
            throw new DomainRuleException("La contraseña actual es incorrecta.");

        usuario.CambiarContrasena(hasher.Hash(command.NuevaContrasena));
        await unitOfWork.SaveChangesAsync(ct);
    }
}
