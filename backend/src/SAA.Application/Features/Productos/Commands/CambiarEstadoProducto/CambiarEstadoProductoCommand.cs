using MediatR;
using SAA.Application.Features.Productos.Common;

namespace SAA.Application.Features.Productos.Commands.CambiarEstadoProducto;

/// <summary>HU-14: desactivar (Activo = false) o reactivar un producto. No hay borrado físico.</summary>
public sealed record CambiarEstadoProductoCommand(int EjecutadoPorId, int ProductoId, bool Activo) : IRequest<ProductoDto>;
