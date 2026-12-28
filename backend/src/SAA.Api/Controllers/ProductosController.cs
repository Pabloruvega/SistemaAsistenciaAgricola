using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAA.Api.Extensions;
using SAA.Api.Requests;
using SAA.Application.Features.Productos.Commands.CambiarEstadoProducto;
using SAA.Application.Features.Productos.Commands.CrearProducto;
using SAA.Application.Features.Productos.Commands.EditarProducto;
using SAA.Application.Features.Productos.Common;
using SAA.Application.Features.Productos.Queries.ListarProductos;
using SAA.Domain.Constants;

namespace SAA.Api.Controllers;

/// <summary>
/// Catálogo de agroquímicos y fertilizantes (RF14, HU-14). Lo ve cualquier usuario autenticado
/// (para registrar aplicaciones); solo el Super Administrador lo modifica. Con otro rol → 403.
/// </summary>
[ApiController]
[Route("api/productos")]
[Authorize]
public class ProductosController(ISender mediator) : ControllerBase
{
    /// <summary>Productos ordenados por nombre. incluirInactivos=true solo tiene efecto para el Super Administrador.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ProductoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductoDto>>> Listar([FromQuery] bool incluirInactivos = false, CancellationToken ct = default)
        => Ok(await mediator.Send(new ListarProductosQuery(User.ObtenerRol(), incluirInactivos), ct));

    [HttpPost]
    [Authorize(Roles = NombresRol.SuperAdministrador)]
    [ProducesResponseType<ProductoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductoDto>> Crear([FromBody] ProductoRequest request, CancellationToken ct)
    {
        var producto = await mediator.Send(new CrearProductoCommand(
            User.ObtenerUsuarioId(), request.NombreComercial, request.Tipo, request.UnidadPorDefecto), ct);
        return StatusCode(StatusCodes.Status201Created, producto);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = NombresRol.SuperAdministrador)]
    [ProducesResponseType<ProductoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductoDto>> Editar(int id, [FromBody] ProductoRequest request, CancellationToken ct)
        => Ok(await mediator.Send(new EditarProductoCommand(
            User.ObtenerUsuarioId(), id, request.NombreComercial, request.Tipo, request.UnidadPorDefecto), ct));

    /// <summary>Desactiva o reactiva. Un producto desactivado deja de ofrecerse en las aplicaciones nuevas.</summary>
    [HttpPut("{id:int}/estado")]
    [Authorize(Roles = NombresRol.SuperAdministrador)]
    [ProducesResponseType<ProductoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ProductoDto>> CambiarEstado(int id, [FromBody] CambiarEstadoProductoRequest request, CancellationToken ct)
        => Ok(await mediator.Send(new CambiarEstadoProductoCommand(User.ObtenerUsuarioId(), id, request.Activo), ct));
}
