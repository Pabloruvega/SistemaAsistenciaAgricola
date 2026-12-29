import { api } from '@/lib/api'
import type { Ciclo, DatosConfiguracion, EstimacionCosecha } from '@/types/ciclo'

/** CiclosController (api/lotes/{loteId}/ciclo). Un lote tiene a lo sumo un ciclo activo. */

/** Ciclo activo del lote, o null si no tiene (el backend responde 204). */
export const obtenerCicloActivo = (loteId: number) =>
  api.get<Ciclo | ''>(`/api/lotes/${loteId}/ciclo`).then((r) => (r.status === 204 || !r.data ? null : r.data))

export const planificarCiclo = (loteId: number, datos: DatosConfiguracion) =>
  api.post<Ciclo>(`/api/lotes/${loteId}/ciclo`, datos).then((r) => r.data)

export const modificarConfiguracion = (loteId: number, datos: DatosConfiguracion) =>
  api.put<Ciclo>(`/api/lotes/${loteId}/ciclo/configuracion`, datos).then((r) => r.data)

/** fechaSiembra en formato "2026-10-15". */
export const registrarSiembra = (loteId: number, fechaSiembra: string) =>
  api.post<Ciclo>(`/api/lotes/${loteId}/ciclo/inicio`, { fechaSiembra }).then((r) => r.data)

/** RF16: fecha estimada de cosecha corregida por la temperatura desde la siembra (consulta el clima histórico). */
export const obtenerEstimacionCosecha = (loteId: number) =>
  api.get<EstimacionCosecha>(`/api/lotes/${loteId}/ciclo/estimacion-cosecha`).then((r) => r.data)
