namespace SAA.Domain.Policies;

/// <summary>
/// Requisitos mínimos de contraseña (HU-04). Es una regla de negocio que comparten varios
/// casos de uso (registro, cambio y restablecimiento); los Validators de Application la reutilizan.
/// SUPUESTO: el TFT menciona "requisitos mínimos" sin detallarlos; se proponen
/// 8 caracteres como mínimo, al menos una letra y al menos un número.
/// </summary>
public static class PoliticaContrasena
{
    public const int LongitudMinima = 8;
    public const int LongitudMaxima = 72; // BCrypt solo usa los primeros 72 bytes

    /// <summary>Devuelve la lista de requisitos no cumplidos (vacía si la contraseña es válida).</summary>
    public static IReadOnlyList<string> Validar(string? contrasena)
    {
        var errores = new List<string>();
        contrasena ??= string.Empty;

        if (contrasena.Length < LongitudMinima)
            errores.Add($"Debe tener al menos {LongitudMinima} caracteres.");
        if (contrasena.Length > LongitudMaxima)
            errores.Add($"Debe tener como máximo {LongitudMaxima} caracteres.");
        if (!contrasena.Any(char.IsLetter))
            errores.Add("Debe incluir al menos una letra.");
        if (!contrasena.Any(char.IsDigit))
            errores.Add("Debe incluir al menos un número.");

        return errores;
    }
}
