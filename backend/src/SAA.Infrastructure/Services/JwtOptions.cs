namespace SAA.Infrastructure.Services;

/// <summary>
/// Configuración del JWT (sección "Jwt" de appsettings / variables de entorno Jwt__*).
/// La clave (Key) NUNCA va en appsettings ni en Git: en desarrollo se carga con user-secrets
/// y en producción con la variable de entorno Jwt__Key (Unidad 6, punto 8.1).
/// </summary>
public sealed class JwtOptions
{
    public const string Seccion = "Jwt";
    public const int LongitudMinimaClave = 32; // 256 bits para HMAC-SHA256

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;

    /// <summary>Duración de la sesión. Por defecto 8 horas: una jornada de trabajo en el campo.</summary>
    public int ExpiracionHoras { get; set; } = 8;
}
