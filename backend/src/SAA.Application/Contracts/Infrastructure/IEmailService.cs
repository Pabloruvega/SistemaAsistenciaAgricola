using SAA.Domain.ValueObjects;

namespace SAA.Application.Contracts.Infrastructure;

/// <summary>
/// Contrato de envío de correos. Recibe el token (no el enlace): armar la URL del frontend
/// es un detalle de infraestructura. En desarrollo la implementación escribe el correo en la
/// consola; en producción se reemplaza por Resend sin tocar los casos de uso.
/// </summary>
public interface IEmailService
{
    /// <summary>RF01: enlace de activación de la cuenta recién registrada.</summary>
    Task EnviarActivacionCuentaAsync(Email destino, string nombre, string token, CancellationToken ct = default);

    /// <summary>RF03: enlace para restablecer la contraseña.</summary>
    Task EnviarRecuperacionContrasenaAsync(Email destino, string nombre, string token, CancellationToken ct = default);
}
