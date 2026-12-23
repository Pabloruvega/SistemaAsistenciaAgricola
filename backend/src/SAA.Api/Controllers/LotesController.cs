using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Api.Extensions;
using SAA.Api.Requests;
using SAA.Application.Features.Lotes.Commands.CrearLote;
using SAA.Application.Features.Lotes.Commands.EditarLote;
using SAA.Application.Features.Lotes.Commands.EliminarLote;
using SAA.Application.Features.Lotes.Common;
using SAA.Application.Features.Lotes.Queries.ListarLotes;
using SAA.Application.Features.Lotes.Queries.ObtenerLote;

namespace SAA.Api.Controllers;

/// <summary>
/// Lotes georreferenciados (RF05 a RF08). Requiere sesión; los permisos finos (propietario,
/// asesor, lectura, Administrador de solo lectura) los decide el caso de uso con PoliticaAccesoLote.
/// </summary>
[ApiController]
[Route("api/lotes")]
[Authorize]
public class LotesController(ISender mediator) : ControllerBase
{
    /// <summary>RF08: lotes del usuario (el Administrador y el Super Administrador ven todos).</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<LoteDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LoteDto>>> Listar(CancellationToken ct)
        => Ok(await mediator.Send(new ListarLotesQuery(User.ObtenerUsuarioId(), User.ObtenerRol()), ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<LoteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoteDto>> Obtener(int id, CancellationToken ct)
        => Ok(await mediator.Send(new ObtenerLoteQuery(User.ObtenerUsuarioId(), User.ObtenerRol(), id), ct));

    /// <summary>RF05: crea el lote y devuelve su superficie calculada.</summary>
    [HttpPost]
    [ProducesResponseType<LoteDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<LoteDto>> Crear([FromBody] GuardarLoteRequest request, CancellationToken ct)
    {
        var lote = await mediator.Send(new CrearLoteCommand(
            User.ObtenerUsuarioId(), User.ObtenerRol(), request.Nombre, request.Perimetro, request.Ubicacion), ct);
        return CreatedAtAction(nameof(Obtener), new { id = lote.Id }, lote);
    }

    /// <summary>RF06: modifica nombre, perímetro y ubicación; recalcula la superficie si cambia el perímetro.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<LoteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<LoteDto>> Editar(int id, [FromBody] GuardarLoteRequest request, CancellationToken ct)
        => Ok(await mediator.Send(new EditarLoteCommand(
            User.ObtenerUsuarioId(), User.ObtenerRol(), id, request.Nombre, request.Perimetro, request.Ubicacion), ct));

    /// <summary>RF07: borrado lógico. El frontend pide confirmación explícita antes (RNF16).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await mediator.Send(new EliminarLoteCommand(User.ObtenerUsuarioId(), User.ObtenerRol(), id), ct);
        return NoContent();
    }
}
