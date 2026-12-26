namespace SAA.Domain.Enums;

/// <summary>
/// Estado del ciclo productivo (tabla ciclo_productivo, enum nativo cycle_status):
///  - Planificado: creado con su configuración y el mes estimado de inicio; todavía no se sembró.
///  - EnCurso: se registró la fecha real de siembra o trasplante.
///  - Cosechado: cerrado con el registro de cosecha (Fase 5).
/// Igual que los otros enums nativos: en PostgreSQL se pueden agregar valores, no quitarlos.
/// </summary>
public enum EstadoCiclo
{
    Planificado,
    EnCurso,
    Cosechado,
}
