using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Api.Extensions;
using SAA.Api.Requests;
using SAA.Application.Features.Usuarios.Commands.ActualizarPerfil;
using SAA.Application.Features.Usuarios.Commands.CambiarContrasena;
using SAA.Application.Features.Usuarios.Common;
using SAA.Application.Features.Usuarios.Queries.ObtenerPerfil;

namespace SAA.Api.Controllers;

/// <summary>RF04: el usuario autenticado consulta y edita SU propio perfil (cualquier rol).</summary>
[ApiController]
[Route("api/perfil")]
[Authorize]
public class PerfilController(ISender mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<UsuarioDto>> Obtener(CancellationToken ct)
        => Ok(await mediator.Send(new ObtenerPerfilQuery(User.ObtenerUsuarioId()), ct));

    /// <summary>Edita el nombre. El correo no se edita acá: solo lo modifica el Administrador.</summary>
    [HttpPut]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioDto>> Actualizar([FromBody] ActualizarPerfilRequest request, CancellationToken ct)
        => Ok(await mediator.Send(new ActualizarPerfilCommand(User.ObtenerUsuarioId(), request.NombreCompleto), ct));

    /// <summary>HU-04: cambio de contraseña confirmando la actual.</summary>
    [HttpPut("contrasena")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CambiarContrasena([FromBody] CambiarContrasenaRequest request, CancellationToken ct)
    {
        await mediator.Send(new CambiarContrasenaCommand(User.ObtenerUsuarioId(), request.ContrasenaActual, request.NuevaContrasena), ct);
        return NoContent();
    }
}
