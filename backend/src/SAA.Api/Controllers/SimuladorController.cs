using Microsoft.AspNetCore.Mvc;
using SAA.Application.Insumos;

namespace SAA.Api.Controllers;

/// <summary>
/// Adelanto de la fase 3 (RF11): recibe un escenario y devuelve los insumos sin guardar nada.
/// El controlador no calcula: solo traduce HTTP al caso de uso.
/// En la fase 1 se le agrega [Authorize(Roles = "Productor,IngenieroAgronomo")].
/// </summary>
[ApiController]
[Route("api/simulador")]
public class SimuladorController(SimularInsumosHandler handler) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<SimularInsumosResponse>> Simular(SimularInsumosRequest request, CancellationToken ct)
        => Ok(await handler.EjecutarAsync(request, ct));
}
