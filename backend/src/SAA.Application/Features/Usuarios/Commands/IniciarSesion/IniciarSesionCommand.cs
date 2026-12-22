using MediatR;
using SAA.Application.Features.Usuarios.Common;

namespace SAA.Application.Features.Usuarios.Commands.IniciarSesion;

/// <summary>RF02: inicio de sesión con correo y contraseña.</summary>
public sealed record IniciarSesionCommand(string Email, string Contrasena) : IRequest<IniciarSesionResponse>;

/// <summary>Token de sesión (JWT) y datos básicos del usuario para el frontend.</summary>
public sealed record IniciarSesionResponse(string Token, DateTimeOffset ExpiraEn, UsuarioDto Usuario);
