using SAA.Domain.Entities;

namespace SAA.Domain.Interfaces;

/// <summary>Puerto de persistencia del catálogo de productos (RF14).</summary>
public interface IProductoCatalogoRepositorio
{
    /// <summary>Con seguimiento de cambios (para editar o cambiar el estado).</summary>
    Task<ProductoCatalogo?> ObtenerPorIdAsync(int id, CancellationToken ct = default);

    /// <summary>Ordenados por nombre. Sin incluirInactivos, solo los que se pueden usar en aplicaciones.</summary>
    Task<IReadOnlyList<ProductoCatalogo>> ListarAsync(bool incluirInactivos, CancellationToken ct = default);

    /// <summary>Compara sin distinguir mayúsculas. excluirId: el propio producto al editarlo.</summary>
    Task<bool> ExisteNombreAsync(string nombreNormalizado, int? excluirId, CancellationToken ct = default);

    Task AgregarAsync(ProductoCatalogo producto, CancellationToken ct = default);
}
