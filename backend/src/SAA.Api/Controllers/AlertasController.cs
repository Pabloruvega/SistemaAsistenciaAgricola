using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Api.Extensions;
using SAA.Application.Features.Clima.Commands.MonitorearClima;
using SAA.Application.Features.Clima.Queries.ListarAlertasLote;
using SAA.Domain.Constants;

namespace SAA.Api.Controllers;

/// <summary>Alertas climáticas (RF12, RF13).</summary>
[ApiController]
[Authorize]
public class AlertasController(ISender mediator) : ControllerBase
{
    /// <summary>Últimas alertas del lote (las ve quien puede ver el lote).</summary>
    [HttpGet("api/lotes/{loteId:int}/alertas")]
    [ProducesResponseType<IReadOnlyList<AlertaClimaticaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AlertaClimaticaDto>>> Listar(int loteId, [FromQuery] int limite = 50, CancellationToken ct = default)
        => Ok(await mediator.Send(new ListarAlertasLoteQuery(User.ObtenerUsuarioId(), User.ObtenerRol(), loteId, limite), ct));

    /// <summary>
    /// Ejecuta una vuelta del monitoreo ahora, sin esperar los 30 minutos (Super Administrador).
    /// Sirve para probar el envío de alertas por email.
    /// </summary>
    [HttpPost("api/clima/monitoreo")]
    [Authorize(Roles = NombresRol.SuperAdministrador)]
    [ProducesResponseType<ResultadoMonitoreo>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ResultadoMonitoreo>> EjecutarMonitoreo(CancellationToken ct)
        => Ok(await mediator.Send(new MonitorearClimaCommand(), ct));
}
