using SAA.Domain.Entities;
using SAA.Domain.Enums;

namespace SAA.Domain.Interfaces;

/// <summary>Puerto de persistencia de los enlaces de activación y recuperación.</summary>
public interface ITokenUsuarioRepositorio
{
    Task<TokenUsuario?> ObtenerPorHashAsync(string hashToken, TipoTokenUsuario tipo, CancellationToken ct = default);
    Task AgregarAsync(TokenUsuario token, CancellationToken ct = default);

    /// <summary>Invalida los tokens anteriores sin usar del mismo tipo (al pedir uno nuevo).</summary>
    Task InvalidarPendientesAsync(int usuarioId, TipoTokenUsuario tipo, DateTimeOffset ahora, CancellationToken ct = default);
}
