using MediatR;
using SAA.Application.Features.Productos.Common;
using SAA.Domain.Constants;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Productos.Queries.ListarProductos;

public sealed class ListarProductosHandler(IProductoCatalogoRepositorio productos)
    : IRequestHandler<ListarProductosQuery, IReadOnlyList<ProductoDto>>
{
    public async Task<IReadOnlyList<ProductoDto>> Handle(ListarProductosQuery query, CancellationToken ct)
    {
        var inactivos = query.IncluirInactivos && query.Rol == NombresRol.SuperAdministrador;
        var lista = await productos.ListarAsync(inactivos, ct);
        return lista.Select(ProductoDto.Desde).ToList();
    }
}
