using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Api.Extensions;
using SAA.Api.Requests;
using SAA.Application.Features.Ciclos.Commands.IniciarCiclo;
using SAA.Application.Features.Ciclos.Commands.ModificarConfiguracion;
using SAA.Application.Features.Ciclos.Commands.PlanificarCiclo;
using SAA.Application.Features.Ciclos.Common;
using SAA.Application.Features.Ciclos.Queries.ObtenerCicloActivo;
using SAA.Application.Features.Ciclos.Queries.ObtenerEstimacionCosecha;

namespace SAA.Api.Controllers;

/// <summary>
/// Ciclo productivo activo de un lote y su configuración de cultivo (RF09, RF10).
/// Un lote tiene a lo sumo un ciclo activo, por eso la ruta es singular: /api/lotes/{loteId}/ciclo.
/// Los permisos son los del lote: lo modifican quienes pueden editar el lote.
/// </summary>
[ApiController]
[Route("api/lotes/{loteId:int}/ciclo")]
[Authorize]
public class CiclosController(ISender mediator) : ControllerBase
{
    /// <summary>Ciclo activo con insumos calculados sobre la superficie actual. 204 si el lote no tiene ciclo.</summary>
    [HttpGet]
    [ProducesResponseType<CicloDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CicloDto>> Obtener(int loteId, CancellationToken ct)
    {
        var ciclo = await mediator.Send(new ObtenerCicloActivoQuery(User.ObtenerUsuarioId(), User.ObtenerRol(), loteId), ct);
        return ciclo is null ? NoContent() : Ok(ciclo);
    }

    /// <summary>Planifica el ciclo con la configuración precargada desde el cultivo (HU-09).</summary>
    [HttpPost]
    [ProducesResponseType<CicloDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CicloDto>> Planificar(int loteId, [FromBody] PlanificarCicloRequest request, CancellationToken ct)
    {
        var ciclo = await mediator.Send(new PlanificarCicloCommand(
            User.ObtenerUsuarioId(), User.ObtenerRol(), loteId, request.TipoCultivoId, request.VariedadCultivoId,
            request.Modalidad, request.MesEstimadoInicio, request.Marco, request.Riego), ct);
        return CreatedAtAction(nameof(Obtener), new { loteId }, ciclo);
    }

    [HttpPut("configuracion")]
    [ProducesResponseType<CicloDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CicloDto>> ModificarConfiguracion(
        int loteId, [FromBody] ModificarConfiguracionRequest request, CancellationToken ct)
        => Ok(await mediator.Send(new ModificarConfiguracionCommand(
            User.ObtenerUsuarioId(), User.ObtenerRol(), loteId, request.TipoCultivoId, request.VariedadCultivoId,
            request.Modalidad, request.MesEstimadoInicio, request.Marco, request.Riego), ct));

    /// <summary>Registra la fecha real de siembra o trasplante: Planificado → EnCurso.</summary>
    [HttpPost("inicio")]
    [ProducesResponseType<CicloDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CicloDto>> Iniciar(int loteId, [FromBody] IniciarCicloRequest request, CancellationToken ct)
        => Ok(await mediator.Send(new IniciarCicloCommand(
            User.ObtenerUsuarioId(), User.ObtenerRol(), loteId, request.FechaSiembra), ct));

    /// <summary>
    /// RF16: fecha estimada de cosecha corregida por la temperatura desde la siembra. Si la API de clima no
    /// responde, devuelve la del ciclo vegetativo con Resultado "SinClima" (no es un error). 404 sin ciclo activo.
    /// </summary>
    [HttpGet("estimacion-cosecha")]
    [ProducesResponseType<EstimacionCosechaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EstimacionCosechaDto>> EstimacionCosecha(int loteId, CancellationToken ct)
        => Ok(await mediator.Send(new ObtenerEstimacionCosechaQuery(User.ObtenerUsuarioId(), User.ObtenerRol(), loteId), ct));
}
