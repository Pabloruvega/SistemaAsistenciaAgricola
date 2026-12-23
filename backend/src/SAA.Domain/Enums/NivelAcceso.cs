namespace SAA.Domain.Enums;

/// <summary>
/// Nivel de permiso de un usuario sobre un lote (tabla acceso_lote, enum access_level).
///  - Propietario: el productor dueño; puede editarlo, eliminarlo y compartirlo.
///  - Asesor: típicamente el ingeniero agrónomo; puede editarlo pero no eliminarlo.
///  - Lectura: solo puede verlo.
/// Igual que AccionAuditoria: en PostgreSQL se pueden agregar valores, no quitarlos.
/// </summary>
public enum NivelAcceso
{
    Propietario,
    Asesor,
    Lectura,
}
