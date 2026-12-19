using SAA.Application.Contracts.Infrastructure;

namespace SAA.Infrastructure.Services;

/// <summary>
/// Hash de contraseñas con BCrypt (RNF07). Factor de costo 12, como define el TFT:
/// cada verificación tarda del orden de cientos de milisegundos, lo que vuelve muy
/// lentos los ataques de fuerza bruta contra una base filtrada.
/// </summary>
public sealed class BCryptPasswordHasher : IPasswordHasher
{
    private const int FactorDeCosto = 12;

    public string Hash(string contrasena) =>
        BCrypt.Net.BCrypt.HashPassword(contrasena, FactorDeCosto);

    public bool Verificar(string contrasena, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(contrasena, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false; // hash con formato inválido: se trata como contraseña incorrecta
        }
    }
}
