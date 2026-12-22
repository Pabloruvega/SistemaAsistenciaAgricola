using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Services;

/// <summary>
/// Implementación de desarrollo de IEmailService: en lugar de enviar el correo, lo escribe en el log
/// con el enlace completo, para poder copiarlo desde la terminal.
/// Se reemplaza por ResendEmailService cuando haya un dominio verificado; los casos de uso no cambian.
/// </summary>
public sealed class ConsolaEmailService(IOptions<AppOptions> opciones, ILogger<ConsolaEmailService> logger) : IEmailService
{
    private readonly string _urlFrontend = opciones.Value.UrlFrontend.TrimEnd('/');

    public Task EnviarActivacionCuentaAsync(Email destino, string nombre, string token, CancellationToken ct = default)
    {
        var enlace = $"{_urlFrontend}/activar-cuenta?token={Uri.EscapeDataString(token)}";
        logger.LogInformation(
            "\n=== CORREO (simulado) ===\nPara: {Destino}\nAsunto: Activá tu cuenta del Sistema de Asistencia Agrícola\n" +
            "Hola {Nombre}, abrí este enlace para activar tu cuenta (vence en 48 horas):\n{Enlace}\n=========================",
            destino, nombre, enlace);
        return Task.CompletedTask;
    }

    public Task EnviarRecuperacionContrasenaAsync(Email destino, string nombre, string token, CancellationToken ct = default)
    {
        var enlace = $"{_urlFrontend}/restablecer-contrasena?token={Uri.EscapeDataString(token)}";
        logger.LogInformation(
            "\n=== CORREO (simulado) ===\nPara: {Destino}\nAsunto: Restablecé tu contraseña\n" +
            "Hola {Nombre}, abrí este enlace para elegir una contraseña nueva (vence en 30 minutos y sirve una sola vez):\n{Enlace}\n=========================",
            destino, nombre, enlace);
        return Task.CompletedTask;
    }
}
