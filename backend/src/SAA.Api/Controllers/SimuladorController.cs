using Microsoft.AspNetCore.Mvc;
using SAA.Application.Features.Insumos.Queries.SimularInsumos;

namespace SAA.Api.Controllers;

/// <summary>
/// Simulador de bordos (RF11): recibe un escenario y devuelve los insumos sin guardar nada.
/// El controller no calcula ni valida reglas: solo traduce HTTP al caso de uso.
/// Los errores los resuelve el GlobalExceptionHandler (sin try/catch aquí).
/// En la fase 1 se le agrega [Authorize(Roles = "Productor,IngenieroAgronomo")].
/// </summary>
[ApiController]
[Route("api/simulador")]
public class SimuladorController(SimularInsumosHandler handler) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<SimularInsumosResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<SimularInsumosResponse>> Simular([FromBody] SimularInsumosQuery query, CancellationToken ct)
        => Ok(await handler.Handle(query, ct));
}
