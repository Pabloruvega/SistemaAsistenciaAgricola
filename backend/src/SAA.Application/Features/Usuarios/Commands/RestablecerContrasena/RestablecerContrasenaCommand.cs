using MediatR;

namespace SAA.Application.Features.Usuarios.Commands.RestablecerContrasena;

/// <summary>RF03: el usuario define una contraseña nueva usando el enlace recibido por correo.</summary>
public sealed record RestablecerContrasenaCommand(string Token, string NuevaContrasena) : IRequest;
