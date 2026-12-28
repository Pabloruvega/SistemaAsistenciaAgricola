using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Api.Extensions;
using SAA.Api.Requests;
using SAA.Application.Features.Clima.Commands.ActualizarMisPreferencias;
using SAA.Application.Features.Clima.Commands.MonitorearClima;
using SAA.Application.Features.Clima.Common;
using SAA.Application.Features.Clima.Queries.ObtenerEstadoClima;
using SAA.Application.Features.Clima.Queries.ObtenerMisPreferencias;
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

    /// <summary>Qué tipos de alerta recibe el usuario autenticado y por qué canal (HU-13).</summary>
    [HttpGet("api/perfil/alertas")]
    [ProducesResponseType<IReadOnlyList<PreferenciaAlertaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PreferenciaAlertaDto>>> MisPreferencias(CancellationToken ct)
        => Ok(await mediator.Send(new ObtenerMisPreferenciasQuery(User.ObtenerUsuarioId()), ct));

    /// <summary>
    /// Guarda las preferencias del usuario autenticado. Ejemplo:
    /// { "preferencias": [ { "evento": "Helada", "email": true, "push": false } ] }
    /// </summary>
    [HttpPut("api/perfil/alertas")]
    [ProducesResponseType<IReadOnlyList<PreferenciaAlertaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<PreferenciaAlertaDto>>> ActualizarPreferencias(
        [FromBody] ActualizarPreferenciasRequest request, CancellationToken ct)
        => Ok(await mediator.Send(new ActualizarMisPreferenciasCommand(User.ObtenerUsuarioId(), request.Preferencias ?? []), ct));

    /// <summary>
    /// Si el monitoreo climático está funcionando (RNF21). La pantalla de clima lo usa para avisar que las
    /// alertas están en pausa mientras el pronóstico no responde; el resto del sistema sigue igual.
    /// </summary>
    [HttpGet("api/clima/estado")]
    [ProducesResponseType<EstadoServicioClima>(StatusCodes.Status200OK)]
    public async Task<ActionResult<EstadoServicioClima>> EstadoServicio(CancellationToken ct)
        => Ok(await mediator.Send(new ObtenerEstadoClimaQuery(), ct));
}
