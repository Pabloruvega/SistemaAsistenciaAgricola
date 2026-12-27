namespace SAA.Domain.Enums;

/// <summary>
/// Tipo de evento de una alerta climática (RF12).
///  - Helada y CalorExtremo: con los umbrales de cada cultivo.
///  - LluviaIntensa y VientoFuerte: con umbrales generales, iguales para todos (UmbralesGenerales).
/// El granizo no se detecta: Open-Meteo solo lo pronostica con algunos modelos y no está confirmado para la zona.
/// Igual que los otros enums nativos de PostgreSQL: se pueden agregar valores, no quitarlos ni renombrarlos.
/// </summary>
public enum TipoEventoClimatico
{
    Helada,
    CalorExtremo,
    LluviaIntensa,
    VientoFuerte,
}
