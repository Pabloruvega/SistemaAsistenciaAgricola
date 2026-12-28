namespace SAA.Domain.Enums;

/// <summary>
/// Acciones críticas que quedan en la bitácora (RNF13). En PostgreSQL es el enum nativo audit_action.
///
/// Se agregan valores al final a medida que avanzan las fases (eliminación de lotes, cierre de ciclos…):
/// PostgreSQL permite agregar valores a un enum, pero no quitarlos. Por eso nunca se borra ni se renombra uno.
/// </summary>
public enum AccionAuditoria
{
    // ---------- Acceso (fase 1) ----------
    InicioSesionExitoso,
    InicioSesionFallido,
    CuentaBloqueada,
    RecuperacionSolicitada,
    ContrasenaRestablecida,
    ContrasenaCambiada,

    // ---------- Gestión de usuarios (fase 1) ----------
    UsuarioRegistrado,
    SuperAdministradorInicialCreado,
    CuentaActivada,
    PerfilActualizado,
    EmailCambiado,

    // ---------- Lotes (fase 2) ----------
    LoteCreado,
    LoteEditado,
    LoteEliminado,

    // ---------- Ciclo productivo (fase 3) ----------
    CicloPlanificado,
    ConfiguracionCultivoModificada,
    CicloIniciado,

    // ---------- Catálogo de productos (fase 5) ----------
    ProductoCreado,
    ProductoEditado,
    ProductoDesactivado,
    ProductoReactivado,
}
