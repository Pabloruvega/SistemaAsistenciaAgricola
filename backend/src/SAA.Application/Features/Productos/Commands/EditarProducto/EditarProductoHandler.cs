using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Productos.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Productos.Commands.EditarProducto;

/// <summary>
/// Cambiar el nombre o el tipo no altera las aplicaciones ya registradas: guardan su propia dosis y unidad,
/// y el historial de un ciclo cerrado tiene su copia (snapshot).
/// </summary>
public sealed class EditarProductoHandler(
    IProductoCatalogoRepositorio productos,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork) : IRequestHandler<EditarProductoCommand, ProductoDto>
{
    public async Task<ProductoDto> Handle(EditarProductoCommand command, CancellationToken ct)
    {
        var producto = await productos.ObtenerPorIdAsync(command.ProductoId, ct)
            ?? throw new NotFoundException(nameof(ProductoCatalogo), command.ProductoId);

        var nombre = ProductoCatalogo.NormalizarNombre(command.NombreComercial);
        if (await productos.ExisteNombreAsync(nombre, producto.Id, ct))
            throw new ConflictoException($"Ya existe un producto llamado \"{nombre}\" en el catálogo.");

        var antes = new { nombre = producto.NombreComercial, tipo = producto.Tipo.ToString(), unidad = producto.UnidadPorDefecto.ToString() };
        producto.Editar(nombre, command.Tipo, command.UnidadPorDefecto);
        var despues = new { nombre = producto.NombreComercial, tipo = producto.Tipo.ToString(), unidad = producto.UnidadPorDefecto.ToString() };
        if (antes.Equals(despues)) return ProductoDto.Desde(producto); // sin cambios: no se audita

        await auditoria.AgregarAsync(RegistroAuditoria.Crear(
            AccionAuditoria.ProductoEditado, command.EjecutadoPorId, nameof(ProductoCatalogo), producto.Id, reloj.AhoraUtc,
            DetallesAuditoria.Json(new { antes, despues })), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return ProductoDto.Desde(producto);
    }
}
