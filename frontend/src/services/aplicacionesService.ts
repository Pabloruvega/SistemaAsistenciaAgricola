import { api } from '@/lib/api'
import type { Aplicacion, DatosAplicacion } from '@/types/aplicacion'

/** AplicacionesController (api/lotes/{loteId}/ciclo/aplicaciones). */

/** Aplicaciones del ciclo activo; null si el lote no tiene ciclo activo (el backend responde 404). */
export const listarAplicaciones = (loteId: number) =>
  api
    .get<Aplicacion[]>(`/api/lotes/${loteId}/ciclo/aplicaciones`, { validateStatus: (s) => (s >= 200 && s < 300) || s === 404 })
    .then((r) => (r.status === 404 ? null : r.data))

export const registrarAplicacion = (loteId: number, datos: DatosAplicacion) =>
  api.post<Aplicacion>(`/api/lotes/${loteId}/ciclo/aplicaciones`, datos).then((r) => r.data)
