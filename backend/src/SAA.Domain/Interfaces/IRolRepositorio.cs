using SAA.Domain.Entities;

namespace SAA.Domain.Interfaces;

/// <summary>Puerto de lectura del catálogo de roles.</summary>
public interface IRolRepositorio
{
    Task<Rol?> ObtenerPorNombreAsync(string nombre, CancellationToken ct = default);
}
