using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

public class ProductoCatalogoRepositorio(SaaDbContext context) : IProductoCatalogoRepositorio
{
    public Task<ProductoCatalogo?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        context.ProductosCatalogo.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<ProductoCatalogo>> ListarAsync(bool incluirInactivos, CancellationToken ct = default) =>
        await context.ProductosCatalogo.AsNoTracking()
            .Where(p => incluirInactivos || p.Activo)
            .OrderBy(p => p.NombreComercial)
            .ToListAsync(ct);

    public Task<bool> ExisteNombreAsync(string nombreNormalizado, int? excluirId, CancellationToken ct = default)
    {
        var buscado = nombreNormalizado.ToLower();
        return context.ProductosCatalogo.AnyAsync(p => p.NombreComercial.ToLower() == buscado && p.Id != excluirId, ct);
    }

    public async Task AgregarAsync(ProductoCatalogo producto, CancellationToken ct = default) =>
        await context.ProductosCatalogo.AddAsync(producto, ct);
}
