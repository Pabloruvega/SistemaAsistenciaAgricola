using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Domain.Entities;

/// <summary>
/// Preferencia de un usuario para un tipo de alerta climática (tabla preferencia_alerta, HU-13, RF13):
/// si la recibe por email y por notificación push.
///
/// Reglas:
///  - Sin fila para un evento, el usuario recibe esa alerta por todos los canales (activado por defecto,
///    para que nadie deje de enterarse sin haberlo elegido).
///  - Con los dos canales apagados no se le envía nada de ese evento, pero la alerta igual queda
///    registrada en el lote y se ve en la pantalla.
///  - El canal push se guarda desde ahora; los envíos push llegan en la Fase 6 (PWA).
/// </summary>
public class PreferenciaAlerta : BaseEntity
{
    public int UsuarioId { get; private set; }
    public TipoEventoClimatico Evento { get; private set; }
    public bool Email { get; private set; }
    public bool Push { get; private set; }
    public DateTimeOffset ActualizadaEn { get; private set; }

    private PreferenciaAlerta() { } // requerido por EF Core

    public static PreferenciaAlerta Crear(int usuarioId, TipoEventoClimatico evento, bool email, bool push, DateTimeOffset ahora)
    {
        if (usuarioId <= 0) throw new DomainRuleException("La preferencia debe pertenecer a un usuario.");
        if (!Enum.IsDefined(evento)) throw new DomainRuleException("El tipo de alerta no es válido.");
        return new PreferenciaAlerta { UsuarioId = usuarioId, Evento = evento, Email = email, Push = push, ActualizadaEn = ahora };
    }

    public void Cambiar(bool email, bool push, DateTimeOffset ahora)
    {
        if (Email == email && Push == push) return;
        Email = email;
        Push = push;
        ActualizadaEn = ahora;
    }

    /// <summary>¿El usuario recibe este evento por email? Sin preferencia guardada, sí.</summary>
    public static bool RecibeEmail(IEnumerable<PreferenciaAlerta> preferenciasDelUsuario, TipoEventoClimatico evento) =>
        preferenciasDelUsuario.FirstOrDefault(p => p.Evento == evento)?.Email ?? true;

    /// <summary>¿El usuario recibe este evento por push? Sin preferencia guardada, sí.</summary>
    public static bool RecibePush(IEnumerable<PreferenciaAlerta> preferenciasDelUsuario, TipoEventoClimatico evento) =>
        preferenciasDelUsuario.FirstOrDefault(p => p.Evento == evento)?.Push ?? true;
}
