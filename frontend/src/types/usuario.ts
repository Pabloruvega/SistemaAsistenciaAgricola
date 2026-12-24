/**
 * Tipos que reflejan los DTO del backend (SAA.Application).
 * ASP.NET Core serializa en camelCase, por eso "nombreCompleto" y no "NombreCompleto".
 */

/** Nombres de rol tal como viajan en el JWT y en la API (sin espacios ni tildes). */
export const ROLES = {
  Productor: 'Productor',
  IngenieroAgronomo: 'IngenieroAgronomo',
  Administrador: 'Administrador',
  SuperAdministrador: 'SuperAdministrador',
} as const

export type Rol = (typeof ROLES)[keyof typeof ROLES]

/** Texto para mostrar en pantalla de cada rol. */
export const NOMBRE_VISIBLE_ROL: Record<Rol, string> = {
  Productor: 'Productor',
  IngenieroAgronomo: 'Ingeniero Agrónomo',
  Administrador: 'Administrador',
  SuperAdministrador: 'Super Administrador',
}

/** Roles que se pueden asignar al registrar un usuario (RF01). El Super Administrador no se asigna. */
export const ROLES_ASIGNABLES: Rol[] = [ROLES.Productor, ROLES.IngenieroAgronomo, ROLES.Administrador]

/** RF05: crean lotes el Productor, el Ingeniero Agrónomo y el Super Administrador (PoliticaAccesoLote.PuedeCrear). */
export const ROLES_CREAN_LOTES: Rol[] = [ROLES.Productor, ROLES.IngenieroAgronomo, ROLES.SuperAdministrador]

/** Roles que pueden administrar usuarios (coincide con [Authorize] de UsuariosController). */
export const ROLES_ADMINISTRACION: Rol[] = [ROLES.Administrador, ROLES.SuperAdministrador]

/** UsuarioDto */
export interface Usuario {
  id: number
  nombreCompleto: string
  email: string
  rol: Rol
  emailConfirmado: boolean
  fechaAlta: string
}

/** IniciarSesionResponse */
export interface RespuestaInicioSesion {
  token: string
  expiraEn: string
  usuario: Usuario
}
