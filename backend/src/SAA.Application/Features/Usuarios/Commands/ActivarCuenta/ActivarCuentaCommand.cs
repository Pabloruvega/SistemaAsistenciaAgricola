using MediatR;

namespace SAA.Application.Features.Usuarios.Commands.ActivarCuenta;

/// <summary>RF01: el usuario abre el enlace del correo y su cuenta queda activada.</summary>
public sealed record ActivarCuentaCommand(string Token) : IRequest;
