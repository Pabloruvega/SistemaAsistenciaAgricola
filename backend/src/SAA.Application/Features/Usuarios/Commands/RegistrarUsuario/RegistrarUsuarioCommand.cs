using MediatR;
using SAA.Application.Features.Usuarios.Common;

namespace SAA.Application.Features.Usuarios.Commands.RegistrarUsuario;

/// <summary>
/// RF01: el Administrador registra un usuario con nombre, correo, contraseña y rol.
/// La cuenta nace sin activar y se envía un enlace de activación por correo.
/// EjecutadoPorId (quién registra, para la bitácora) lo pone el controller desde el token, nunca el body.
/// </summary>
public sealed record RegistrarUsuarioCommand(int EjecutadoPorId, string NombreCompleto, string Email, string Contrasena, string Rol)
    : IRequest<UsuarioDto>;
