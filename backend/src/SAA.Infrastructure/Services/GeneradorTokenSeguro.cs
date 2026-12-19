using System.Security.Cryptography;
using System.Text;
using SAA.Application.Contracts.Infrastructure;

namespace SAA.Infrastructure.Services;

/// <summary>
/// Tokens de los enlaces de activación y recuperación.
/// - El token: 32 bytes aleatorios de un generador criptográfico (64 caracteres hexadecimales),
///   imposible de adivinar. Viaja solo en el correo.
/// - El hash: SHA-256 del token. Es lo único que se guarda en la base de datos.
/// Alcanza con SHA-256 (sin BCrypt) porque el token ya es aleatorio y largo, no una contraseña humana.
/// </summary>
public sealed class GeneradorTokenSeguro : IGeneradorTokenSeguro
{
    private const int BytesAleatorios = 32;

    public TokenSeguro Generar()
    {
        var token = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(BytesAleatorios));
        return new TokenSeguro(token, CalcularHash(token));
    }

    public string CalcularHash(string token) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
