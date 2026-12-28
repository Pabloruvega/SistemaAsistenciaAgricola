using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Productos.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Productos.Commands.CrearProducto;

/// <summary>No se permiten dos productos con el mismo nombre comercial (sin distinguir mayúsculas) → 409.</summary>
public sealed class CrearProductoHandler(
    IProductoCatalogoRepositorio productos,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork) : IRequestHandler<CrearProductoCommand, ProductoDto>
{
    public async Task<ProductoDto> Handle(CrearProductoCommand command, CancellationToken ct)
    {
        var ahora = reloj.AhoraUtc;
        var nombre = ProductoCatalogo.NormalizarNombre(command.NombreComercial);
        if (await productos.ExisteNombreAsync(nombre, null, ct))
            throw new ConflictoException($"Ya existe un producto llamado \"{nombre}\" en el catálogo.");

        var producto = ProductoCatalogo.Crear(nombre, command.Tipo, command.UnidadPorDefecto, ahora);
        await productos.AgregarAsync(producto, ct);
        await auditoria.AgregarAsync(RegistroAuditoria.CrearSobreEntidadNueva(
            AccionAuditoria.ProductoCreado, command.EjecutadoPorId, producto, ahora,
            DetallesAuditoria.Json(new { nombre = producto.NombreComercial, tipo = producto.Tipo.ToString(), unidad = producto.UnidadPorDefecto.ToString() })), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return ProductoDto.Desde(producto);
    }
}
