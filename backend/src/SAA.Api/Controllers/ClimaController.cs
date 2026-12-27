using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Api.Extensions;
using SAA.Application.Features.Clima.Queries.ObtenerPronosticoLote;

namespace SAA.Api.Controllers;

/// <summary>Clima de un lote (Fase 4). Los permisos son los del lote: lo ve quien puede ver el lote.</summary>
[ApiController]
[Route("api/lotes/{loteId:int}/pronostico")]
[Authorize]
public class ClimaController(ISender mediator) : ControllerBase
{
    /// <summary>Pronóstico de 1 a 5 días (3 por defecto) y riesgos según el cultivo del ciclo activo.</summary>
    [HttpGet]
    [ProducesResponseType<PronosticoLoteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<PronosticoLoteDto>> Obtener(int loteId, [FromQuery] int dias = 3, CancellationToken ct = default)
        => Ok(await mediator.Send(new ObtenerPronosticoLoteQuery(User.ObtenerUsuarioId(), User.ObtenerRol(), loteId, dias), ct));
}
