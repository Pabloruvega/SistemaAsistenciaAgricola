using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Api.Extensions;
using SAA.Api.Requests;
using SAA.Application.Features.Usuarios.Commands.CambiarEmailUsuario;
using SAA.Application.Features.Usuarios.Commands.RegistrarUsuario;
using SAA.Application.Features.Usuarios.Common;
using SAA.Application.Features.Usuarios.Queries.ListarUsuarios;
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
    /// <summary>Listado de todos los usuarios con su rol y estado de activación.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UsuarioDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> Listar(CancellationToken ct)
        => Ok(await mediator.Send(new ListarUsuariosQuery(), ct));

    /// <summary>RF01 / HU-01: registra un usuario y le envía el enlace de activación.</summary>
    [HttpPost]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> Registrar([FromBody] RegistrarUsuarioRequest request, CancellationToken ct)
    {
        var usuario = await mediator.Send(new RegistrarUsuarioCommand(
            User.ObtenerUsuarioId(), request.NombreCompleto, request.Email, request.Contrasena, request.Rol), ct);
        return StatusCode(StatusCodes.Status201Created, usuario);
    }

    /// <summary>
    /// RF04: el correo de un usuario solo lo cambia el Administrador. Si la cuenta no estaba
    /// activada, se envía un enlace de activación nuevo al correo corregido.
    /// </summary>
    [HttpPut("{id:int}/email")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> CambiarEmail(int id, [FromBody] CambiarEmailUsuarioRequest request, CancellationToken ct)
        => Ok(await mediator.Send(new CambiarEmailUsuarioCommand(User.ObtenerUsuarioId(), id, request.NuevoEmail), ct));
}
