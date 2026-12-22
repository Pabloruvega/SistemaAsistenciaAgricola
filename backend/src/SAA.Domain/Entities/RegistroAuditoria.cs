using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Domain.Entities;

/// <summary>
/// Bitácora inmutable de acciones críticas (tabla registro_auditoria, RNF13).
/// Registra qué acción se ejecutó, quién la hizo, sobre qué entidad y en qué momento.
///
/// Inmutable: no tiene ningún método que la modifique después de creada, y el repositorio
/// solo permite agregar y consultar. Solo el Super Administrador puede leerla.
/// </summary>
public class RegistroAuditoria : BaseEntity
{
    public const int LongitudMaximaTipoEntidad = 50;

    /// <summary>Quién ejecutó la acción. Vacío cuando no hay usuario (por ejemplo, un login con un correo inexistente).</summary>
    public int? UsuarioId { get; private set; }
    public Usuario? Usuario { get; private set; }

    public AccionAuditoria Accion { get; private set; }

    /// <summary>Tipo de la entidad afectada: "Usuario", y en las fases siguientes "Lote", "CicloProductivo"…</summary>
    public string TipoEntidad { get; private set; } = string.Empty;

    /// <summary>Id de la entidad afectada (sin clave foránea, porque puede ser de distintas tablas).</summary>
    public int? EntidadId { get; private set; }

    public DateTimeOffset Momento { get; private set; }

    /// <summary>Datos adicionales en JSON (columna jsonb). Nunca contraseñas ni tokens.</summary>
    public string Detalles { get; private set; } = "{}";

    /// <summary>
    /// Entidad recién creada que todavía no tiene Id (lo asigna la base al insertar).
    /// La persistencia completa EntidadId con el Id real antes de guardar el registro.
    /// No se guarda en la base.
    /// </summary>
    public BaseEntity? EntidadPendiente { get; private set; }

    private RegistroAuditoria() { } // requerido por EF Core

    public static RegistroAuditoria Crear(
        AccionAuditoria accion,
        int? usuarioId,
        string tipoEntidad,
        int? entidadId,
        DateTimeOffset momento,
        string? detallesJson = null)
    {
        if (string.IsNullOrWhiteSpace(tipoEntidad))
            throw new DomainRuleException("El tipo de entidad es obligatorio.");
        if (tipoEntidad.Length > LongitudMaximaTipoEntidad)
            throw new DomainRuleException($"El tipo de entidad no puede superar los {LongitudMaximaTipoEntidad} caracteres.");

        return new RegistroAuditoria
        {
            Accion = accion,
            UsuarioId = usuarioId,
            TipoEntidad = tipoEntidad,
            EntidadId = entidadId,
            Momento = momento,
            Detalles = string.IsNullOrWhiteSpace(detallesJson) ? "{}" : detallesJson
        };
    }

    /// <summary>
    /// Para acciones sobre una entidad que se crea en el mismo caso de uso (por ejemplo, un usuario
    /// recién registrado): el Id se completa al guardar, en la misma transacción.
    /// </summary>
    public static RegistroAuditoria CrearSobreEntidadNueva(
        AccionAuditoria accion,
        int? usuarioId,
        BaseEntity entidad,
        DateTimeOffset momento,
        string? detallesJson = null)
    {
        ArgumentNullException.ThrowIfNull(entidad);
        var registro = Crear(accion, usuarioId, entidad.GetType().Name, entidad.Id == 0 ? null : entidad.Id, momento, detallesJson);
        if (entidad.Id == 0)
            registro.EntidadPendiente = entidad;
        return registro;
    }

    /// <summary>Lo llama la persistencia, una sola vez, cuando la entidad nueva ya tiene Id.</summary>
    public void ResolverEntidadPendiente()
    {
        if (EntidadPendiente is null) return;
        if (EntidadPendiente.Id == 0)
            throw new DomainRuleException("La entidad auditada todavía no tiene Id.");
        EntidadId = EntidadPendiente.Id;
        // Si quien ejecutó la acción es la misma entidad nueva (alta del Super Administrador inicial)
        if (UsuarioId is null && EntidadPendiente is Usuario)
            UsuarioId = EntidadPendiente.Id;
        EntidadPendiente = null;
    }

    /// <summary>
    /// Eventos de seguridad según el TFT (isSecurityEvent): intentos de inicio de sesión fallidos
    /// y cambios de contraseña. Se agregan el bloqueo de cuenta y la recuperación, que son parte de ambos.
    /// </summary>
    public bool EsEventoDeSeguridad() => EsAccionDeSeguridad(Accion);

    public static bool EsAccionDeSeguridad(AccionAuditoria accion) => AccionesDeSeguridad.Contains(accion);

    public static readonly IReadOnlyList<AccionAuditoria> AccionesDeSeguridad =
    [
        AccionAuditoria.InicioSesionFallido,
        AccionAuditoria.CuentaBloqueada,
        AccionAuditoria.RecuperacionSolicitada,
        AccionAuditoria.ContrasenaRestablecida,
        AccionAuditoria.ContrasenaCambiada,
    ];
}
