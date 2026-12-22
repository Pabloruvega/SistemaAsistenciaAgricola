namespace SAA.Infrastructure.Services;

/// <summary>
/// Configuración de Resend (sección "Resend" / variables de entorno Resend__*).
/// Si ApiKey está vacía, se usa ConsolaEmailService (desarrollo).
/// </summary>
public sealed class CorreoResendOptions
{
    public const string Seccion = "Resend";

    /// <summary>API key con permiso "Sending access". Nunca en appsettings ni en Git: variable Resend__ApiKey.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Remitente. Sin dominio propio (MVP) solo funciona onboarding@resend.dev, y Resend únicamente
    /// entrega a la dirección de la cuenta. Con un dominio verificado se cambia la variable
    /// Resend__Remitente (por ejemplo "SAA &lt;notificaciones@midominio.com.ar&gt;") sin tocar código.
    /// </summary>
    public string Remitente { get; set; } = "Sistema de Asistencia Agrícola <onboarding@resend.dev>";

    public bool EstaConfigurado => !string.IsNullOrWhiteSpace(ApiKey);
}
