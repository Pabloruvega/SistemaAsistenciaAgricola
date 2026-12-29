using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Api.Extensions;
using SAA.Api.Requests;
using SAA.Application.Features.Aplicaciones.Commands.RegistrarAplicacion;
using SAA.Application.Features.Aplicaciones.Common;
using SAA.Application.Features.Aplicaciones.Queries.ListarAplicaciones;

namespace SAA.Api.Controllers;

/// <summary>
/// Aplicaciones de fertilizantes y agroquímicos en el ciclo activo de un lote (RF15, HU-15).
/// Los permisos son los del lote: las ve quien ve el lote y las registra quien puede editarlo.
/// </summary>
[ApiController]
[Route("api/lotes/{loteId:int}/ciclo/aplicaciones")]
[Authorize]
public class AplicacionesController(ISender mediator) : ControllerBase
{
    /// <summary>Aplicaciones del ciclo activo, de la más reciente a la más antigua. 404 si el lote no tiene ciclo activo.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<AplicacionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AplicacionDto>>> Listar(int loteId, CancellationToken ct)
        => Ok(await mediator.Send(new ListarAplicacionesQuery(User.ObtenerUsuarioId(), User.ObtenerRol(), loteId), ct));

    [HttpPost]
    [ProducesResponseType<AplicacionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AplicacionDto>> Registrar(int loteId, [FromBody] RegistrarAplicacionRequest request, CancellationToken ct)
    {
        var aplicacion = await mediator.Send(new RegistrarAplicacionCommand(
            User.ObtenerUsuarioId(), User.ObtenerRol(), loteId, request.ProductoId, request.Dosis, request.Unidad,
            request.FechaAplicacion, request.Observaciones), ct);
        return StatusCode(StatusCodes.Status201Created, aplicacion);
    }
}
