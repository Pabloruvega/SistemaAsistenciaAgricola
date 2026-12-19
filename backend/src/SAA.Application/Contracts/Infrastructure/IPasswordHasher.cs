namespace SAA.Application.Contracts.Infrastructure;

/// <summary>
/// Contrato para proteger contraseñas (RNF07). La implementación (BCrypt) vive en Infrastructure:
/// si mañana se cambia de algoritmo, Application y Domain no se tocan.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Calcula el hash de una contraseña en texto plano.</summary>
    string Hash(string contrasena);

    /// <summary>Compara una contraseña en texto plano con un hash guardado.</summary>
    bool Verificar(string contrasena, string hash);
}
