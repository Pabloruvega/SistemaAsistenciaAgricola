using SAA.Domain.Entities;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Interfaces;

/// <summary>Puerto de persistencia de usuarios. Lo implementa Infrastructure con EF Core.</summary>
public interface IUsuarioRepositorio
{
    Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default);

    /// <summary>Busca por correo (ya normalizado por el Value Object). Incluye el Rol.</summary>
    Task<Usuario?> ObtenerPorEmailAsync(Email email, CancellationToken ct = default);

    Task<bool> ExisteEmailAsync(Email email, CancellationToken ct = default);
    Task AgregarAsync(Usuario usuario, CancellationToken ct = default);
}
