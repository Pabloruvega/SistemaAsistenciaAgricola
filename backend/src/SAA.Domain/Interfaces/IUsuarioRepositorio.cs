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

    /// <summary>Indica si existe al menos un usuario con ese rol (por ejemplo, un Super Administrador).</summary>
    Task<bool> ExisteConRolAsync(string nombreRol, CancellationToken ct = default);

    /// <summary>Todos los usuarios con su Rol, ordenados por nombre (pantalla de administración).</summary>
    Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken ct = default);

    Task AgregarAsync(Usuario usuario, CancellationToken ct = default);
}
