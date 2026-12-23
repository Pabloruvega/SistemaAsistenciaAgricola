using SAA.Domain.Constants;
using SAA.Domain.Entities;

namespace SAA.Domain.Policies;

/// <summary>
/// Quién puede hacer qué con un lote. Combina el ROL del usuario con su ACCESO al lote:
///
/// | Rol / acceso                    | Ver | Editar | Eliminar |
/// |---------------------------------|-----|--------|----------|
/// | Super Administrador             | Sí  | Sí     | Sí       |  acceso completo para asistir (RF01, nota)
/// | Administrador                   | Sí  | No     | No       |  ve todos, sin modificar (RF09, nota; HU-08)
/// | Propietario                     | Sí  | Sí     | Sí       |  RF07: "eliminar un lote propio"
/// | Asesor                          | Sí  | Sí     | No       |  canEdit()
/// | Lectura                         | Sí  | No     | No       |
/// | Sin acceso                      | No  | No     | No       |
/// </summary>
public static class PoliticaAccesoLote
{
    public static bool PuedeVer(string rol, Lote lote, int usuarioId) =>
        rol is NombresRol.SuperAdministrador or NombresRol.Administrador || lote.AccesoDe(usuarioId) is not null;

    public static bool PuedeEditar(string rol, Lote lote, int usuarioId) =>
        rol == NombresRol.SuperAdministrador || (lote.AccesoDe(usuarioId)?.PuedeEditar() ?? false);

    public static bool PuedeEliminar(string rol, Lote lote, int usuarioId) =>
        rol == NombresRol.SuperAdministrador || (lote.AccesoDe(usuarioId)?.EsPropietario() ?? false);

    /// <summary>RF05: crean lotes el Productor y el Ingeniero Agrónomo (y el Super Administrador).</summary>
    public static bool PuedeCrear(string rol) =>
        rol is NombresRol.Productor or NombresRol.IngenieroAgronomo or NombresRol.SuperAdministrador;
}
