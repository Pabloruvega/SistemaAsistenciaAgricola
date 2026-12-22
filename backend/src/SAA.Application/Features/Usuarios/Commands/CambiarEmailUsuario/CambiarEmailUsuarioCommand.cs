using MediatR;
using SAA.Application.Features.Usuarios.Common;

namespace SAA.Application.Features.Usuarios.Commands.CambiarEmailUsuario;

/// <summary>
/// RF04: "el correo electrónico solo puede ser modificado por el Administrador".
/// EjecutadoPorId lo pone el controller desde el token; UsuarioId sale de la ruta.
/// </summary>
public sealed record CambiarEmailUsuarioCommand(int EjecutadoPorId, int UsuarioId, string NuevoEmail) : IRequest<UsuarioDto>;
