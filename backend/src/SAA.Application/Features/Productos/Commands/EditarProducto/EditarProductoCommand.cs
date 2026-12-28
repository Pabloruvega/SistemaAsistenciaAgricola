using MediatR;
using SAA.Application.Features.Productos.Common;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Productos.Commands.EditarProducto;

/// <summary>HU-14: edición de un producto. ProductoId sale de la ruta.</summary>
public sealed record EditarProductoCommand(int EjecutadoPorId, int ProductoId, string NombreComercial, TipoProducto Tipo, UnidadMedida UnidadPorDefecto)
    : IRequest<ProductoDto>;
