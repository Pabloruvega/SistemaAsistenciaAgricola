namespace SAA.Application.Contracts.Infrastructure;

/// <summary>Enlace de un solo uso: el token viaja en el correo y solo el hash se guarda en la base.</summary>
public sealed record TokenSeguro(string Token, string Hash);

/// <summary>
/// Genera los tokens aleatorios de los enlaces de activación (RF01) y recuperación (RF03).
/// </summary>
public interface IGeneradorTokenSeguro
{
    /// <summary>Crea un token aleatorio criptográficamente seguro y su hash.</summary>
    TokenSeguro Generar();

    /// <summary>Calcula el hash de un token recibido (para buscarlo en la base).</summary>
    string CalcularHash(string token);
}
