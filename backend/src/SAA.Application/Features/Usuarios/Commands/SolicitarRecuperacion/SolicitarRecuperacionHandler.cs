using MediatR;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Usuarios.Commands.SolicitarRecuperacion;

/// <summary>
/// RF03 / HU-03. Termina SIEMPRE sin error, exista o no el correo: la API responde lo mismo en
/// ambos casos y así no "confirma ni niega" qué correos están registrados.
/// Solo se envía el enlace si la cuenta existe y está activada. Pedir un enlace nuevo invalida los anteriores.
/// </summary>
public sealed class SolicitarRecuperacionHandler(
    IUsuarioRepositorio usuarios,
    ITokenUsuarioRepositorio tokensUsuario,
    IGeneradorTokenSeguro generadorToken,
    IEmailService email,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SolicitarRecuperacionCommand>
{
    public async Task Handle(SolicitarRecuperacionCommand command, CancellationToken ct)
    {
        var ahora = reloj.AhoraUtc;
        var usuario = await usuarios.ObtenerPorEmailAsync(Email.Crear(command.Email), ct);

        if (usuario is null || !usuario.EmailConfirmado)
            return; // misma respuesta que en el caso exitoso

        await tokensUsuario.InvalidarPendientesAsync(usuario.Id, TipoTokenUsuario.RecuperacionContrasena, ahora, ct);

        var tokenSeguro = generadorToken.Generar();
        await tokensUsuario.AgregarAsync(
            TokenUsuario.Crear(usuario.Id, TipoTokenUsuario.RecuperacionContrasena, tokenSeguro.Hash, ahora), ct);
        await auditoria.AgregarAsync(RegistroAuditoria.Crear(
            AccionAuditoria.RecuperacionSolicitada, usuario.Id, nameof(Usuario), usuario.Id, ahora), ct);
        await unitOfWork.SaveChangesAsync(ct);

        await email.EnviarRecuperacionContrasenaAsync(usuario.Email, usuario.NombreCompleto, tokenSeguro.Token, ct);
    }
}
