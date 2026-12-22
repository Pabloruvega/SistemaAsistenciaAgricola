using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Usuarios.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Usuarios.Commands.RegistrarUsuario;

/// <summary>
/// RF01 / HU-01. Crea el usuario, su enlace de activación y el registro de auditoría en UNA transacción,
/// y después envía el correo.
/// </summary>
public sealed class RegistrarUsuarioHandler(
    IUsuarioRepositorio usuarios,
    IRolRepositorio roles,
    ITokenUsuarioRepositorio tokensUsuario,
    IPasswordHasher hasher,
    IGeneradorTokenSeguro generadorToken,
    IEmailService email,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegistrarUsuarioCommand, UsuarioDto>
{
    public async Task<UsuarioDto> Handle(RegistrarUsuarioCommand command, CancellationToken ct)
    {
        var ahora = reloj.AhoraUtc;
        var correo = Email.Crear(command.Email);

        // 1. RF01: el correo no puede estar duplicado (→ 409). El índice único de la base es la segunda barrera.
        if (await usuarios.ExisteEmailAsync(correo, ct))
            throw new ConflictoException($"Ya existe un usuario registrado con el correo {correo}.");

        var rol = await roles.ObtenerPorNombreAsync(command.Rol, ct)
            ?? throw new NotFoundException(nameof(Rol), command.Rol);

        // 2. El dominio crea el usuario sin activar; la contraseña se guarda como hash (RNF07)
        var usuario = Usuario.Crear(command.NombreCompleto, correo, hasher.Hash(command.Contrasena), rol.Id, ahora);

        // 3. Enlace de activación: el token va al correo, en la base solo queda su hash
        var tokenSeguro = generadorToken.Generar();
        var tokenActivacion = TokenUsuario.Crear(usuario, TipoTokenUsuario.ActivacionCuenta, tokenSeguro.Hash, ahora);

        await usuarios.AgregarAsync(usuario, ct);
        await tokensUsuario.AgregarAsync(tokenActivacion, ct);

        // 4. Bitácora (RNF13): quién registró a quién. El Id del usuario nuevo se completa al guardar.
        await auditoria.AgregarAsync(RegistroAuditoria.CrearSobreEntidadNueva(
            AccionAuditoria.UsuarioRegistrado, command.EjecutadoPorId, usuario, ahora,
            DetallesAuditoria.Json(new { correo = correo.Value, rol = rol.Nombre })), ct);

        await unitOfWork.SaveChangesAsync(ct); // usuario + token + auditoría, o ninguno

        // 5. Efecto secundario después de guardar: si el correo falla, el usuario ya existe
        await email.EnviarActivacionCuentaAsync(usuario.Email, usuario.NombreCompleto, tokenSeguro.Token, ct);

        return UsuarioDto.Desde(usuario, rol.Nombre);
    }
}
