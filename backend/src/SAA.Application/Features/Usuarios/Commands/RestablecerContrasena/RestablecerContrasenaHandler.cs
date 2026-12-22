using MediatR;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Usuarios.Commands.RestablecerContrasena;

/// <summary>
/// RF03 / RNF12: el enlace vence a los 30 minutos y se invalida tras su primer uso
/// (las dos reglas las aplica TokenUsuario.MarcarUsado). Cambiar la contraseña también
/// levanta un bloqueo por intentos fallidos (Usuario.CambiarContrasena).
/// </summary>
public sealed class RestablecerContrasenaHandler(
    ITokenUsuarioRepositorio tokensUsuario,
    IUsuarioRepositorio usuarios,
    IPasswordHasher hasher,
    IGeneradorTokenSeguro generadorToken,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RestablecerContrasenaCommand>
{
    public async Task Handle(RestablecerContrasenaCommand command, CancellationToken ct)
    {
        var ahora = reloj.AhoraUtc;
        var hash = generadorToken.CalcularHash(command.Token);

        var token = await tokensUsuario.ObtenerPorHashAsync(hash, TipoTokenUsuario.RecuperacionContrasena, ct)
            ?? throw new DomainRuleException("El enlace de recuperación no es válido. Pedí uno nuevo.");

        token.MarcarUsado(ahora); // "ya fue utilizado" o "expiró" → 422, y el frontend ofrece pedir otro

        var usuario = await usuarios.ObtenerPorIdAsync(token.UsuarioId, ct)
            ?? throw new NotFoundException(nameof(Usuario), token.UsuarioId);

        usuario.CambiarContrasena(hasher.Hash(command.NuevaContrasena));
        await auditoria.AgregarAsync(RegistroAuditoria.Crear(
            AccionAuditoria.ContrasenaRestablecida, usuario.Id, nameof(Usuario), usuario.Id, ahora), ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
