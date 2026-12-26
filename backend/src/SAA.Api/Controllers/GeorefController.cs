using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Georef.Queries.ListarLocalidades;
using SAA.Application.Features.Georef.Queries.ObtenerUbicacion;

namespace SAA.Api.Controllers;

/// <summary>
/// Datos administrativos desde Georef. El frontend no llama a Georef directamente: pasa por el backend,
/// que tiene el adaptador, el tiempo de espera y el manejo de fallas (C08). Requiere sesión.
/// </summary>
[ApiController]
[Route("api/georef")]
[Authorize]
public class GeorefController(ISender mediator) : ControllerBase
{
    /// <summary>Provincia, departamento y municipio de un punto. 503 si Georef no responde.</summary>
    [HttpGet("ubicacion")]
    [ProducesResponseType<UbicacionGeoref>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<UbicacionGeoref>> Ubicacion([FromQuery] double lat, [FromQuery] double lon, CancellationToken ct)
        => Ok(await mediator.Send(new ObtenerUbicacionQuery(lat, lon), ct));

    /// <summary>Localidades de un departamento (código INDEC, por ejemplo 70084).</summary>
    [HttpGet("localidades")]
    [ProducesResponseType<IReadOnlyList<EntidadGeoref>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<IReadOnlyList<EntidadGeoref>>> Localidades([FromQuery] string departamentoId, CancellationToken ct)
        => Ok(await mediator.Send(new ListarLocalidadesQuery(departamentoId), ct));
}
