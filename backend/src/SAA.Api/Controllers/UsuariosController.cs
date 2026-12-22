using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Application.Features.Usuarios.Commands.RegistrarUsuario;
using SAA.Application.Features.Usuarios.Common;
using SAA.Domain.Constants;

namespace SAA.Api.Controllers;

/// <summary>
/// Administración de usuarios. RF01: solo el Administrador registra usuarios; el Super Administrador
/// también puede, porque tiene acceso completo al sistema. Sin token → 401; con otro rol → 403.
/// </summary>
[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = NombresRol.Administrador + "," + NombresRol.SuperAdministrador)]
public class UsuariosController(ISender mediator) : ControllerBase
{
    /// <summary>RF01 / HU-01: registra un usuario y le envía el enlace de activación.</summary>
    [HttpPost]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> Registrar([FromBody] RegistrarUsuarioCommand command, CancellationToken ct)
    {
        var usuario = await mediator.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created, usuario);
    }
}
