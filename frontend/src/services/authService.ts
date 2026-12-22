import { api } from '@/lib/api'
import type { RespuestaInicioSesion } from '@/types/usuario'

/** Endpoints públicos de AuthController (api/auth). */

export const iniciarSesion = (email: string, contrasena: string) =>
  api.post<RespuestaInicioSesion>('/api/auth/login', { email, contrasena }).then((r) => r.data)

export const activarCuenta = (token: string) => api.post('/api/auth/activar-cuenta', { token })

export const solicitarRecuperacion = (email: string) =>
  api.post<{ mensaje: string }>('/api/auth/solicitar-recuperacion', { email }).then((r) => r.data)

export const restablecerContrasena = (token: string, nuevaContrasena: string) =>
  api.post('/api/auth/restablecer-contrasena', { token, nuevaContrasena })
