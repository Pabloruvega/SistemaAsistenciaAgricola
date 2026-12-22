using MediatR;
using SAA.Application.Features.Usuarios.Common;

namespace SAA.Application.Features.Usuarios.Commands.ActualizarPerfil;

/// <summary>
/// RF04: el usuario edita su nombre. El correo no se incluye a propósito:
/// solo el Administrador puede modificarlo.
/// </summary>
public sealed record ActualizarPerfilCommand(int UsuarioId, string NombreCompleto) : IRequest<UsuarioDto>;
