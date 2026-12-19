import axios from 'axios'

/**
 * Cliente HTTP único del frontend.
 * La URL del backend sale de la variable de entorno VITE_API_URL (archivo .env),
 * nunca escrita en el código (RNF25).
 */
export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  timeout: 10_000,
})

// Fase 1: un interceptor agregará el encabezado "Authorization: Bearer <token>" a cada request.

export interface HealthResponse {
  estado: string
  baseDeDatos: boolean
  hora: string
}

export const obtenerSalud = () => api.get<HealthResponse>('/api/health').then((r) => r.data)
