using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Productos.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Productos.Commands.CambiarEstadoProducto;

/// <summary>Pedir el estado que ya tiene responde 422 (lo decide el dominio).</summary>
public sealed class CambiarEstadoProductoHandler(
    IProductoCatalogoRepositorio productos,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork) : IRequestHandler<CambiarEstadoProductoCommand, ProductoDto>
{
    public async Task<ProductoDto> Handle(CambiarEstadoProductoCommand command, CancellationToken ct)
    {
        var producto = await productos.ObtenerPorIdAsync(command.ProductoId, ct)
            ?? throw new NotFoundException(nameof(ProductoCatalogo), command.ProductoId);

        if (command.Activo) producto.Activar();
        else producto.Desactivar();

        await auditoria.AgregarAsync(RegistroAuditoria.Crear(
            command.Activo ? AccionAuditoria.ProductoReactivado : AccionAuditoria.ProductoDesactivado,
            command.EjecutadoPorId, nameof(ProductoCatalogo), producto.Id, reloj.AhoraUtc,
            DetallesAuditoria.Json(new { nombre = producto.NombreComercial })), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return ProductoDto.Desde(producto);
    }
}
