using MediatR;
using SAA.Application.Features.Productos.Common;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Productos.Commands.CrearProducto;

/// <summary>HU-14: alta de un producto del catálogo (solo Super Administrador, lo controla el endpoint).</summary>
public sealed record CrearProductoCommand(int EjecutadoPorId, string NombreComercial, TipoProducto Tipo, UnidadMedida UnidadPorDefecto)
    : IRequest<ProductoDto>;
