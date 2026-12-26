using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Application.Features.Cultivos.Queries.ListarCatalogoCultivos;

namespace SAA.Api.Controllers;

/// <summary>
/// Catálogo de cultivos y variedades (solo lectura). Lo consulta cualquier usuario con sesión:
/// lo necesitan el simulador de bordos y la configuración del cultivo para precargar los valores.
/// </summary>
[ApiController]
[Route("api/cultivos")]
[Authorize]
public class CultivosController(ISender mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TipoCultivoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TipoCultivoDto>>> Listar(CancellationToken ct)
        => Ok(await mediator.Send(new ListarCatalogoCultivosQuery(), ct));
}
