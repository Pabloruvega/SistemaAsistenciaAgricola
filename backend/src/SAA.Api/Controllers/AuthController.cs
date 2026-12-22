using MediatR;
using Microsoft.AspNetCore.Mvc;
using SAA.Application.Features.Usuarios.Commands.ActivarCuenta;
using SAA.Application.Features.Usuarios.Commands.IniciarSesion;
using SAA.Application.Features.Usuarios.Commands.RestablecerContrasena;
using SAA.Application.Features.Usuarios.Commands.SolicitarRecuperacion;

namespace SAA.Api.Controllers;

/// <summary>
/// Endpoints públicos de acceso (sin token): login, activación y recuperación de contraseña.
/// El controller no tiene lógica ni try/catch: envía el Command por MediatR y los errores
/// los traduce el GlobalExceptionHandler.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController(ISender mediator) : ControllerBase
{
    /// <summary>RF02: inicio de sesión. Devuelve el JWT (8 horas).</summary>
    [HttpPost("login")]
    [ProducesResponseType<IniciarSesionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IniciarSesionResponse>> Login([FromBody] IniciarSesionCommand command, CancellationToken ct)
        => Ok(await mediator.Send(command, ct));

    /// <summary>RF01: activa la cuenta con el token del enlace recibido por correo.</summary>
    [HttpPost("activar-cuenta")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ActivarCuenta([FromBody] ActivarCuentaCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return NoContent();
    }

    /// <summary>
    /// RF03: pide el enlace de recuperación. Responde siempre lo mismo, exista o no el correo.
    /// </summary>
    [HttpPost("solicitar-recuperacion")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> SolicitarRecuperacion([FromBody] SolicitarRecuperacionCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return Accepted(new { mensaje = "Si el correo está registrado, vas a recibir un enlace para restablecer la contraseña." });
    }

    /// <summary>RF03: define la contraseña nueva con el token del enlace (vence a los 30 minutos).</summary>
    [HttpPost("restablecer-contrasena")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RestablecerContrasena([FromBody] RestablecerContrasenaCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return NoContent();
    }
}
