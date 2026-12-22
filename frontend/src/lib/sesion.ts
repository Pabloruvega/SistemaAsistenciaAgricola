import type { RespuestaInicioSesion, Usuario } from '@/types/usuario'

/**
 * Guardado de la sesión en localStorage (decisión del paso 1e):
 * la sesión sobrevive a recargas durante las 8 horas del token, algo importante con mala señal en el campo.
 * Riesgo conocido: un script inyectado (XSS) podría leerla; React escapa lo que muestra, lo que lo mitiga.
 *
 * Este módulo no depende de React: lo usan tanto el AuthProvider como el interceptor de axios.
 */

const CLAVE = 'saa.sesion'

export interface Sesion {
  token: string
  /** Fecha ISO en que vence el token (la informa el backend). */
  expiraEn: string
  usuario: Usuario
}

export type MotivoCierre = 'manual' | 'expirada'

type Oyente = (motivo: MotivoCierre) => void
const oyentes = new Set<Oyente>()

export function estaVencida(sesion: Sesion): boolean {
  return new Date(sesion.expiraEn).getTime() <= Date.now()
}

/** Devuelve la sesión guardada, o null si no hay, está dañada o ya venció. */
export function leerSesion(): Sesion | null {
  try {
    const crudo = localStorage.getItem(CLAVE)
    if (!crudo) return null
    const sesion = JSON.parse(crudo) as Sesion
    if (!sesion?.token || !sesion.expiraEn || !sesion.usuario || estaVencida(sesion)) {
      localStorage.removeItem(CLAVE)
      return null
    }
    return sesion
  } catch {
    return null
  }
}

export function guardarSesion(respuesta: RespuestaInicioSesion): Sesion {
  const sesion: Sesion = { token: respuesta.token, expiraEn: respuesta.expiraEn, usuario: respuesta.usuario }
  try {
    localStorage.setItem(CLAVE, JSON.stringify(sesion))
  } catch {
    // Navegación privada o almacenamiento lleno: la sesión dura hasta recargar la página.
  }
  return sesion
}

/** Actualiza los datos del usuario (por ejemplo, después de editar el perfil) sin tocar el token. */
export function actualizarUsuarioGuardado(usuario: Usuario): void {
  const sesion = leerSesion()
  if (!sesion) return
  try {
    localStorage.setItem(CLAVE, JSON.stringify({ ...sesion, usuario }))
  } catch {
    // Ver guardarSesion.
  }
}

/** Borra la sesión y avisa a quien esté escuchando (el AuthProvider). */
export function cerrarSesionGuardada(motivo: MotivoCierre): void {
  try {
    localStorage.removeItem(CLAVE)
  } catch {
    // Ver guardarSesion.
  }
  oyentes.forEach((oyente) => oyente(motivo))
}

/** Suscripción al cierre de sesión. Devuelve la función para desuscribirse. */
export function alCerrarSesion(oyente: Oyente): () => void {
  oyentes.add(oyente)
  return () => oyentes.delete(oyente)
}
