import axios, { AxiosError } from 'axios'
import { cerrarSesionGuardada, leerSesion } from '@/lib/sesion'

/**
 * Cliente HTTP único del frontend.
 * La URL del backend sale de la variable de entorno VITE_API_URL (archivo .env),
 * nunca escrita en el código (RNF25).
 */
export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  timeout: 10_000,
})

// RNF08: cada request lleva el token de la sesión, si hay una.
api.interceptors.request.use((config) => {
  const sesion = leerSesion()
  if (sesion) config.headers.Authorization = `Bearer ${sesion.token}`
  return config
})

// Si el backend rechaza un token (vencido o inválido), se cierra la sesión.
// Solo cuando la request llevaba token: un 401 del login (credenciales incorrectas) no cierra nada.
api.interceptors.response.use(
  (respuesta) => respuesta,
  (error: unknown) => {
    if (
      error instanceof AxiosError &&
      error.response?.status === 401 &&
      error.config?.headers?.Authorization
    ) {
      cerrarSesionGuardada('expirada')
    }
    return Promise.reject(error)
  },
)

/** Formato de error del backend (ProblemDetails, RFC 7807) que arma el GlobalExceptionHandler. */
interface ProblemDetails {
  status?: number
  title?: string
  detail?: string
  /** Solo en los 400 de validación: { "Email": ["..."], "Contrasena": ["..."] } */
  errors?: Record<string, string[]>
}

export interface ErrorApi {
  /** Código HTTP, o 0 si no hubo respuesta (sin conexión, servidor caído, tiempo agotado). */
  estado: number
  /** Mensaje general para mostrar al usuario. */
  mensaje: string
  /** Errores por campo, con la clave en minúscula inicial: { email: "...", contrasena: "..." } */
  campos: Record<string, string>
}

/** Convierte cualquier error de una llamada a la API en un mensaje entendible para el usuario. */
export function interpretarError(error: unknown): ErrorApi {
  if (!(error instanceof AxiosError)) {
    return { estado: 0, mensaje: 'Ocurrió un error inesperado.', campos: {} }
  }
  if (!error.response) {
    return {
      estado: 0,
      mensaje: 'No se pudo conectar con el servidor. Revisá tu conexión e intentá de nuevo.',
      campos: {},
    }
  }

  const datos = (error.response.data ?? {}) as ProblemDetails
  const campos: Record<string, string> = {}
  for (const [clave, mensajes] of Object.entries(datos.errors ?? {})) {
    if (mensajes.length > 0) campos[clave.charAt(0).toLowerCase() + clave.slice(1)] = mensajes[0]
  }

  return {
    estado: error.response.status,
    mensaje: datos.detail ?? datos.title ?? 'Ocurrió un error inesperado.',
    campos,
  }
}

export interface HealthResponse {
  estado: string
  baseDeDatos: boolean
  hora: string
}

export const obtenerSalud = () => api.get<HealthResponse>('/api/health').then((r) => r.data)
