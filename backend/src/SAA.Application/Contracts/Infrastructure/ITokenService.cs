using SAA.Domain.Entities;

namespace SAA.Application.Contracts.Infrastructure;

/// <summary>Token de acceso emitido al iniciar sesión.</summary>
public sealed record TokenAcceso(string Token, DateTimeOffset ExpiraEn);

/// <summary>
/// Contrato para emitir el token de sesión (RNF08). La interfaz vive en Application y la
/// implementación JWT en Infrastructure (Unidad 6): si se cambia de JWT a otro mecanismo,
/// solo cambia Infrastructure.
/// </summary>
public interface ITokenService
{
    TokenAcceso GenerarToken(Usuario usuario, string nombreRol);
}
