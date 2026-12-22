using MediatR;

namespace SAA.Application.Features.Usuarios.Commands.SolicitarRecuperacion;

/// <summary>RF03: el usuario pide un enlace para restablecer su contraseña.</summary>
public sealed record SolicitarRecuperacionCommand(string Email) : IRequest;
