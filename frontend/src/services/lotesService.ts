import { api } from '@/lib/api'
import type { DatosLote, Lote } from '@/types/lote'

/** LotesController (api/lotes). Los permisos los decide el backend; la pantalla solo los refleja. */

export const listarLotes = () => api.get<Lote[]>('/api/lotes').then((r) => r.data)

export const obtenerLote = (id: number) => api.get<Lote>(`/api/lotes/${id}`).then((r) => r.data)

export const crearLote = (datos: DatosLote) => api.post<Lote>('/api/lotes', datos).then((r) => r.data)

export const editarLote = (id: number, datos: DatosLote) => api.put<Lote>(`/api/lotes/${id}`, datos).then((r) => r.data)

export const eliminarLote = (id: number) => api.delete(`/api/lotes/${id}`)
