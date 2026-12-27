namespace SAA.Domain.Enums;

/// <summary>
/// Tipo de evento de una alerta climática (RF12). Helada y calor extremo los detecta el sistema con los
/// umbrales de cada cultivo; los eventos de las alertas oficiales del SMN (lluvia, tormenta, viento,
/// zonda...) se agregan al final cuando se integre su feed. Igual que los otros enums nativos de
/// PostgreSQL: se pueden agregar valores, no quitarlos ni renombrarlos.
/// </summary>
public enum TipoEventoClimatico
{
    Helada,
    CalorExtremo,
}
