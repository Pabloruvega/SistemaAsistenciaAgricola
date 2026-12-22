using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Application.Features.Auditoria.Queries.ListarRegistrosAuditoria;
using SAA.Domain.Constants;

namespace SAA.Api.Controllers;

/// <summary>RNF13: "el acceso a los logs completos está reservado al Super Administrador".</summary>
[ApiController]
[Route("api/auditoria")]
[Authorize(Roles = NombresRol.SuperAdministrador)]
public class AuditoriaController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Bitácora paginada, del más reciente al más antiguo.
    /// Ejemplo: GET /api/auditoria?pagina=1&amp;tamanoPagina=20&amp;soloSeguridad=true
    /// </summary>
    [HttpGet]
    [ProducesResponseType<PaginaAuditoria>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaginaAuditoria>> Listar([FromQuery] ListarRegistrosAuditoriaQuery query, CancellationToken ct)
        => Ok(await mediator.Send(query, ct));
}
