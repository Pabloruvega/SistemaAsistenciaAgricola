using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Usuarios.Common;
using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Usuarios.Commands.CambiarEmailUsuario;

/// <summary>
/// RF04: el Administrador (o el Super Administrador) cambia el correo de un usuario.
///
/// Reglas:
///  - El correo nuevo no puede pertenecer a otro usuario (→ 409).
///  - Solo un Super Administrador puede cambiar el correo de un Super Administrador (→ 403).
///  - Si la cuenta todavía no estaba activada, se invalida el enlace anterior y se envía uno nuevo
///    al correo corregido: es el caso típico de un correo mal escrito al registrar.
///  - Una cuenta ya activada sigue activada: el Administrador es quien garantiza el correo nuevo.
/// </summary>
public sealed class CambiarEmailUsuarioHandler(
    IUsuarioRepositorio usuarios,
    ITokenUsuarioRepositorio tokensUsuario,
    IGeneradorTokenSeguro generadorToken,
    IEmailService email,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CambiarEmailUsuarioCommand, UsuarioDto>
{
    public async Task<UsuarioDto> Handle(CambiarEmailUsuarioCommand command, CancellationToken ct)
    {
        var ahora = reloj.AhoraUtc;

        var usuario = await usuarios.ObtenerPorIdAsync(command.UsuarioId, ct)
            ?? throw new NotFoundException(nameof(Usuario), command.UsuarioId);
        var ejecutor = await usuarios.ObtenerPorIdAsync(command.EjecutadoPorId, ct)
            ?? throw new NoAutorizadoException("El token no identifica a un usuario válido.");

        if (usuario.Rol?.Nombre == NombresRol.SuperAdministrador && ejecutor.Rol?.Nombre != NombresRol.SuperAdministrador)
            throw new ProhibidoException("Solo un Super Administrador puede cambiar el correo de un Super Administrador.");

        var nuevo = Email.Crear(command.NuevoEmail);
        var anterior = usuario.Email;
        var nombreRol = usuario.Rol?.Nombre ?? string.Empty;

        if (nuevo == anterior)
            return UsuarioDto.Desde(usuario, nombreRol); // mismo correo: no hay nada que cambiar

        if (await usuarios.ExisteEmailAsync(nuevo, ct))
            throw new ConflictoException($"Ya existe un usuario registrado con el correo {nuevo}.");

        usuario.CambiarEmail(nuevo);

        // Cuenta sin activar: el enlace anterior se fue al correo equivocado → se reemplaza
        TokenSeguro? tokenActivacion = null;
        if (!usuario.EmailConfirmado)
        {
            await tokensUsuario.InvalidarPendientesAsync(usuario.Id, TipoTokenUsuario.ActivacionCuenta, ahora, ct);
            tokenActivacion = generadorToken.Generar();
            await tokensUsuario.AgregarAsync(
                TokenUsuario.Crear(usuario.Id, TipoTokenUsuario.ActivacionCuenta, tokenActivacion.Hash, ahora), ct);
        }

        await auditoria.AgregarAsync(RegistroAuditoria.Crear(
            AccionAuditoria.EmailCambiado, ejecutor.Id, nameof(Usuario), usuario.Id, ahora,
            DetallesAuditoria.Json(new
            {
                correoAnterior = anterior.Value,
                correoNuevo = nuevo.Value,
                reenvioActivacion = tokenActivacion is not null
            })), ct);

        await unitOfWork.SaveChangesAsync(ct);

        if (tokenActivacion is not null)
            await email.EnviarActivacionCuentaAsync(usuario.Email, usuario.NombreCompleto, tokenActivacion.Token, ct);

        return UsuarioDto.Desde(usuario, nombreRol);
    }
}
