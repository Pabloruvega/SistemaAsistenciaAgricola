using MediatR;
using SAA.Application.Features.Productos.Common;

namespace SAA.Application.Features.Productos.Queries.ListarProductos;

/// <summary>
/// Catálogo de productos (RF14). Todos los roles lo ven (es de solo lectura salvo para el Super Administrador).
/// IncluirInactivos solo tiene efecto para el Super Administrador; los demás ven solo los activos.
/// </summary>
public sealed record ListarProductosQuery(string Rol, bool IncluirInactivos = false) : IRequest<IReadOnlyList<ProductoDto>>;
