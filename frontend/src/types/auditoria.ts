/** Tipos de la bitácora (RNF13). Reflejan RegistroAuditoriaDto y PaginaAuditoria del backend. */

export interface RegistroAuditoria {
  id: number
  momento: string
  accion: string
  esEventoDeSeguridad: boolean
  usuarioId: number | null
  usuarioNombre: string | null
  usuarioEmail: string | null
  tipoEntidad: string
  entidadId: number | null
  detalles: Record<string, unknown>
}

export interface PaginaAuditoria {
  registros: RegistroAuditoria[]
  total: number
  pagina: number
  tamanoPagina: number
}

/**
 * Nombre en pantalla de cada acción (enum AccionAuditoria del backend).
 * Al agregar una acción en el backend, se agrega acá; si falta, se muestra el nombre técnico.
 */
export const NOMBRE_ACCION: Record<string, string> = {
  InicioSesionExitoso: 'Inicio de sesión',
  InicioSesionFallido: 'Inicio de sesión fallido',
  CuentaBloqueada: 'Cuenta bloqueada',
  RecuperacionSolicitada: 'Recuperación solicitada',
  ContrasenaRestablecida: 'Contraseña restablecida',
  ContrasenaCambiada: 'Contraseña cambiada',
  UsuarioRegistrado: 'Usuario registrado',
  SuperAdministradorInicialCreado: 'Super Administrador creado',
  CuentaActivada: 'Cuenta activada',
  PerfilActualizado: 'Perfil actualizado',
  EmailCambiado: 'Correo cambiado',
  LoteCreado: 'Lote creado',
  LoteEditado: 'Lote editado',
  LoteEliminado: 'Lote eliminado',
  CicloPlanificado: 'Ciclo planificado',
  ConfiguracionCultivoModificada: 'Configuración de cultivo modificada',
  CicloIniciado: 'Ciclo iniciado',
  ProductoCreado: 'Producto agregado al catálogo',
  ProductoEditado: 'Producto editado',
  ProductoDesactivado: 'Producto desactivado',
  ProductoReactivado: 'Producto reactivado',
}

/** Motivos que aparecen en details.motivo, en palabras. */
export const NOMBRE_MOTIVO: Record<string, string> = {
  credenciales_invalidas: 'contraseña incorrecta',
  correo_no_registrado: 'correo no registrado',
  cuenta_bloqueada: 'cuenta bloqueada',
  cuenta_no_activada: 'cuenta sin activar',
  intentos_fallidos: '5 intentos fallidos',
}
