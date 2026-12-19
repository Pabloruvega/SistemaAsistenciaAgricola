namespace SAA.Domain.Policies;

/// <summary>Parámetros de seguridad de acceso definidos en los requerimientos.</summary>
public static class PoliticaAcceso
{
    /// <summary>RF02 / RNF10: intentos fallidos consecutivos antes de bloquear.</summary>
    public const int MaximoIntentosFallidos = 5;

    /// <summary>RF02 / RNF10: duración del bloqueo temporal.</summary>
    public static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(15);

    /// <summary>RF03 / RNF12: vigencia del enlace de recuperación de contraseña.</summary>
    public static readonly TimeSpan VigenciaRecuperacion = TimeSpan.FromMinutes(30);

    /// <summary>
    /// RF01: vigencia del enlace de activación de cuenta.
    /// SUPUESTO: el TFT no la define; se toman 48 horas. Ajustar si el TFT fija otro valor.
    /// </summary>
    public static readonly TimeSpan VigenciaActivacion = TimeSpan.FromHours(48);
}
