using MediatR;

namespace SAA.Application.Features.Usuarios.Commands.CambiarContrasena;

/// <summary>RF04 / HU-04: cambio de contraseña confirmando la actual.</summary>
public sealed record CambiarContrasenaCommand(int UsuarioId, string ContrasenaActual, string NuevaContrasena) : IRequest;
