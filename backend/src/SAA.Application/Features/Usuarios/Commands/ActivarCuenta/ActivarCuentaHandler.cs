using MediatR;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Usuarios.Commands.ActivarCuenta;

/// <summary>
/// RF01. El token recibido se convierte en hash para buscarlo (en la base no está el token real).
/// TokenUsuario.MarcarUsado aplica las reglas: un solo uso y vencimiento (→ 422 si no se cumplen).
/// </summary>
public sealed class ActivarCuentaHandler(
    ITokenUsuarioRepositorio tokensUsuario,
    IUsuarioRepositorio usuarios,
    IGeneradorTokenSeguro generadorToken,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ActivarCuentaCommand>
{
    public async Task Handle(ActivarCuentaCommand command, CancellationToken ct)
    {
        var ahora = reloj.AhoraUtc;
        var hash = generadorToken.CalcularHash(command.Token);

        var token = await tokensUsuario.ObtenerPorHashAsync(hash, TipoTokenUsuario.ActivacionCuenta, ct)
            ?? throw new DomainRuleException("El enlace de activación no es válido.");

        token.MarcarUsado(ahora); // lanza DomainRuleException si ya se usó o venció

        var usuario = await usuarios.ObtenerPorIdAsync(token.UsuarioId, ct)
            ?? throw new NotFoundException(nameof(Usuario), token.UsuarioId);

        usuario.ConfirmarEmail();
        await auditoria.AgregarAsync(RegistroAuditoria.Crear(
            AccionAuditoria.CuentaActivada, usuario.Id, nameof(Usuario), usuario.Id, ahora), ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
