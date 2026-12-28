using System.Net;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Resend;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Clima.Common;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Services.Clima;

/// <summary>Arma el asunto y el cuerpo del correo de alertas. Todo texto variable se codifica para HTML.</summary>
internal static class CorreoAlertas
{
    public static string Asunto(AvisoAlertas a) => a.Alertas.Count == 1
        ? $"Alerta climática: {TextosClima.Nombre(a.Alertas[0].Evento)} en {a.Lote}"
        : $"{a.Alertas.Count} alertas climáticas en {a.Lote}";

    /// <summary>
    /// Pie de atribución: Open-Meteo publica sus datos con licencia CC BY 4.0 y exige citarlo;
    /// OpenWeatherMap pide mencionarlo como fuente.
    /// </summary>
    private static string Atribucion(string proveedor) => proveedor == "Open-Meteo"
        ? "Datos del pronóstico: Open-Meteo (open-meteo.com), licencia CC BY 4.0."
        : $"Datos del pronóstico: {proveedor}.";

    public static string Texto(string nombre, AvisoAlertas a, string enlace)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Hola {nombre},");
        sb.AppendLine($"El pronóstico anticipa riesgos para el lote {a.Lote} ({a.Cultivo}):");
        foreach (var x in a.Alertas)
        {
            sb.AppendLine($"- {TextosClima.Nombre(x.Evento)} el {TextosClima.Fecha(x.Fecha)}: {TextosClima.Detalle(x.Evento, x.ValorPronosticado, x.Umbral)}.");
            sb.AppendLine($"  Qué hacer: {x.AccionRecomendada}");
        }
        sb.AppendLine($"Ver el lote: {enlace}");
        sb.AppendLine("Las recomendaciones son orientativas y no reemplazan el criterio de tu ingeniero agrónomo.");
        sb.Append(Atribucion(a.Proveedor));
        return sb.ToString();
    }

    public static string Html(string nombre, AvisoAlertas a, string enlace)
    {
        static string H(string s) => WebUtility.HtmlEncode(s);
        var filas = new StringBuilder();
        foreach (var x in a.Alertas)
        {
            filas.Append($"""
                <div style="border-left:4px solid #a35c0a;background:#fbf0e1;padding:10px 14px;margin:12px 0;border-radius:4px">
                  <p style="margin:0;font-weight:bold;color:#7a4407">{H(TextosClima.Nombre(x.Evento))} · {H(TextosClima.Fecha(x.Fecha))}</p>
                  <p style="margin:4px 0 0">Pronóstico: {H(TextosClima.Detalle(x.Evento, x.ValorPronosticado, x.Umbral))}.</p>
                  <p style="margin:4px 0 0"><strong>Qué hacer:</strong> {H(x.AccionRecomendada)}</p>
                </div>
                """);
        }
        return $"""
            <div style="font-family:Arial,sans-serif;max-width:560px;margin:0 auto;color:#1f2937">
              <h2 style="color:#244a35">Sistema de Asistencia Agrícola</h2>
              <p>Hola {H(nombre)},</p>
              <p>El pronóstico anticipa riesgos para el lote <strong>{H(a.Lote)}</strong> ({H(a.Cultivo)}):</p>
              {filas}
              <p style="margin:24px 0">
                <a href="{H(enlace)}" style="background:#244a35;color:#ffffff;padding:12px 20px;border-radius:6px;text-decoration:none">Ver el lote</a>
              </p>
              <p style="font-size:13px;color:#6b7280">Las recomendaciones son orientativas y no reemplazan el criterio de tu ingeniero agrónomo.</p>
              <p style="font-size:12px;color:#9ca3af">{H(Atribucion(a.Proveedor))}</p>
            </div>
            """;
    }
}

/// <summary>Textos del aviso al Super Administrador sobre el servicio de pronóstico (RNF20, C01).</summary>
internal static class CorreoServicioClima
{
    public static string Asunto(AvisoServicioClima a) => a.Recuperado
        ? "SAA: el pronóstico del tiempo volvió a funcionar"
        : "SAA: el pronóstico del tiempo no responde";

    public static string Texto(string nombre, AvisoServicioClima a)
    {
        var duracion = TextosClima.Duracion(a.Ahora - a.CaidoDesde);
        return a.Recuperado
            ? $"Hola {nombre},\nEl servicio de pronóstico volvió a responder el {TextosClima.FechaHora(a.Ahora)}, " +
              $"después de {duracion} sin datos. El monitoreo climático sigue con normalidad."
            : $"Hola {nombre},\nNingún proveedor de pronóstico (Open-Meteo ni el respaldo) responde desde el " +
              $"{TextosClima.FechaHora(a.CaidoDesde)}, hace {duracion}. " +
              (a.LotesSinPronostico == 1 ? "Hay 1 lote" : $"Hay {a.LotesSinPronostico} lotes") + " sin monitoreo climático.\n" +
              "El sistema sigue funcionando y reintenta cada 5 minutos. Te avisamos de nuevo cuando vuelva.\n" +
              "Conviene revisar el estado de los proveedores y los logs de la API.";
    }

    public static string Html(string nombre, AvisoServicioClima a)
    {
        var parrafos = Texto(nombre, a).Split('\n').Select(l => $"<p>{WebUtility.HtmlEncode(l)}</p>");
        return $"""
            <div style="font-family:Arial,sans-serif;max-width:560px;margin:0 auto;color:#1f2937">
              <h2 style="color:#244a35">Sistema de Asistencia Agrícola</h2>
              {string.Concat(parrafos)}
            </div>
            """;
    }
}

/// <summary>Desarrollo: escribe el correo de alertas en el log en lugar de enviarlo.</summary>
public sealed class ConsolaNotificadorAlertas(IOptions<AppOptions> opciones, ILogger<ConsolaNotificadorAlertas> logger) : INotificadorAlertas
{
    public Task<bool> EnviarEmailAsync(Email destino, string nombre, AvisoAlertas aviso, CancellationToken ct = default)
    {
        var enlace = $"{opciones.Value.UrlFrontend.TrimEnd('/')}/lotes/{aviso.LoteId}";
        logger.LogInformation("\n=== CORREO (simulado) ===\nPara: {Destino}\nAsunto: {Asunto}\n{Texto}\n=========================",
            destino, CorreoAlertas.Asunto(aviso), CorreoAlertas.Texto(nombre, aviso, enlace));
        return Task.FromResult(true);
    }

    public Task<bool> EnviarAvisoServicioAsync(Email destino, string nombre, AvisoServicioClima aviso, CancellationToken ct = default)
    {
        logger.LogInformation("\n=== CORREO (simulado) ===\nPara: {Destino}\nAsunto: {Asunto}\n{Texto}\n=========================",
            destino, CorreoServicioClima.Asunto(aviso), CorreoServicioClima.Texto(nombre, aviso));
        return Task.FromResult(true);
    }
}

/// <summary>Producción: envía el correo de alertas con Resend. Si falla, lo registra y devuelve false (C02).</summary>
public sealed class ResendNotificadorAlertas(
    IResend resend,
    IOptions<CorreoResendOptions> resendOptions,
    IOptions<AppOptions> appOptions,
    ILogger<ResendNotificadorAlertas> logger) : INotificadorAlertas
{
    public async Task<bool> EnviarEmailAsync(Email destino, string nombre, AvisoAlertas aviso, CancellationToken ct = default)
    {
        var enlace = $"{appOptions.Value.UrlFrontend.TrimEnd('/')}/lotes/{aviso.LoteId}";
        var mensaje = new EmailMessage
        {
            From = resendOptions.Value.Remitente,
            Subject = CorreoAlertas.Asunto(aviso),
            HtmlBody = CorreoAlertas.Html(nombre, aviso, enlace)
        };
        mensaje.To.Add(destino.Value);
        try
        {
            await resend.EmailSendAsync(mensaje, ct);
            logger.LogInformation("Correo de alertas enviado a {Destino} ({Cantidad} alertas, lote {Lote})", destino, aviso.Alertas.Count, aviso.LoteId);
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "No se pudo enviar el correo de alertas a {Destino}: {Mensaje}", destino, ex.Message);
            return false;
        }
    }

    public async Task<bool> EnviarAvisoServicioAsync(Email destino, string nombre, AvisoServicioClima aviso, CancellationToken ct = default)
    {
        var mensaje = new EmailMessage
        {
            From = resendOptions.Value.Remitente,
            Subject = CorreoServicioClima.Asunto(aviso),
            HtmlBody = CorreoServicioClima.Html(nombre, aviso)
        };
        mensaje.To.Add(destino.Value);
        try
        {
            await resend.EmailSendAsync(mensaje, ct);
            logger.LogInformation("Aviso de servicio de pronóstico (recuperado: {Recuperado}) enviado a {Destino}", aviso.Recuperado, destino);
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "No se pudo enviar el aviso de servicio de pronóstico a {Destino}: {Mensaje}", destino, ex.Message);
            return false;
        }
    }
}
