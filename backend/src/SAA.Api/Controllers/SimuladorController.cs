using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Application.Features.Insumos.Queries.SimularInsumos;
using SAA.Domain.Constants;

namespace SAA.Api.Controllers;

/// <summary>
/// Simulador de bordos (RF11): recibe un escenario y devuelve los insumos sin guardar nada.
/// HU-11: lo usan el Productor y el Ingeniero Agrónomo (y el Super Administrador, con acceso completo).
/// </summary>
[ApiController]
[Route("api/simulador")]
[Authorize(Roles = NombresRol.Productor + "," + NombresRol.IngenieroAgronomo + "," + NombresRol.SuperAdministrador)]
public class SimuladorController(ISender mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<SimularInsumosResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<SimularInsumosResponse>> Simular([FromBody] SimularInsumosQuery query, CancellationToken ct)
        => Ok(await mediator.Send(query, ct));
}
