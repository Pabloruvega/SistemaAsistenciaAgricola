using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Resend;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Services;

/// <summary>
/// Envío real de correos con Resend (SDK oficial para .NET). Implementa el mismo contrato
/// IEmailService que ConsolaEmailService: los casos de uso no saben cuál se usa.
///
/// Si el envío falla, NO se propaga la excepción: el caso de uso ya guardó los datos y un error
/// del proveedor de correo no debe convertir el registro en un 500. Se registra en el log
/// (contingencia C02 del TFT: "el sistema registra la alerta igualmente").
/// </summary>
public sealed class ResendEmailService(
    IResend resend,
    IOptions<CorreoResendOptions> resendOptions,
    IOptions<AppOptions> appOptions,
    ILogger<ResendEmailService> logger) : IEmailService
{
    private readonly string _remitente = resendOptions.Value.Remitente;
    private readonly string _urlFrontend = appOptions.Value.UrlFrontend.TrimEnd('/');

    public Task EnviarActivacionCuentaAsync(Email destino, string nombre, string token, CancellationToken ct = default)
    {
        var enlace = $"{_urlFrontend}/activar-cuenta?token={Uri.EscapeDataString(token)}";
        return EnviarAsync(destino, "Activá tu cuenta del Sistema de Asistencia Agrícola", Plantilla(
            nombre,
            "Un administrador te registró en el Sistema de Asistencia Agrícola. Para empezar a usarlo, activá tu cuenta:",
            "Activar mi cuenta",
            enlace,
            "El enlace vence en 48 horas."), ct);
    }

    public Task EnviarRecuperacionContrasenaAsync(Email destino, string nombre, string token, CancellationToken ct = default)
    {
        var enlace = $"{_urlFrontend}/restablecer-contrasena?token={Uri.EscapeDataString(token)}";
        return EnviarAsync(destino, "Restablecé tu contraseña", Plantilla(
            nombre,
            "Recibimos un pedido para restablecer tu contraseña. Si fuiste vos, elegí una nueva:",
            "Elegir contraseña nueva",
            enlace,
            "El enlace vence en 30 minutos y sirve una sola vez. Si no pediste este cambio, ignorá este correo."), ct);
    }

    private async Task EnviarAsync(Email destino, string asunto, string html, CancellationToken ct)
    {
        var mensaje = new EmailMessage
        {
            From = _remitente,
            Subject = asunto,
            HtmlBody = html
        };
        mensaje.To.Add(destino.Value);

        try
        {
            await resend.EmailSendAsync(mensaje, ct);
            logger.LogInformation("Correo enviado a {Destino}: {Asunto}", destino, asunto);
        }
        catch (Exception ex)
        {
            // Sin dominio verificado, Resend solo entrega a la dirección de la cuenta (devuelve 403 para otras)
            logger.LogError(ex, "No se pudo enviar el correo a {Destino} ({Asunto}): {Mensaje}", destino, asunto, ex.Message);
        }
    }

    /// <summary>HTML simple y compatible con la mayoría de los clientes de correo. Todo texto variable se codifica.</summary>
    private static string Plantilla(string nombre, string texto, string boton, string enlace, string pie) => $"""
        <div style="font-family:Arial,sans-serif;max-width:520px;margin:0 auto;color:#1f2937">
          <h2 style="color:#166534">Sistema de Asistencia Agrícola</h2>
          <p>Hola {WebUtility.HtmlEncode(nombre)},</p>
          <p>{texto}</p>
          <p style="margin:28px 0">
            <a href="{WebUtility.HtmlEncode(enlace)}"
               style="background:#166534;color:#ffffff;padding:12px 20px;border-radius:6px;text-decoration:none">{boton}</a>
          </p>
          <p style="font-size:13px;color:#6b7280">{pie}</p>
          <p style="font-size:12px;color:#9ca3af">Si el botón no funciona, copiá este enlace en el navegador:<br>{WebUtility.HtmlEncode(enlace)}</p>
        </div>
        """;
}
