import type { TipoProducto, UnidadMedida } from '@/types/producto'

/** Aplicaciones del ciclo activo (Fase 5, RF15). Refleja AplicacionDto del backend. */

export interface Aplicacion {
  id: number
  productoId: number
  producto: string
  tipoProducto: TipoProducto
  dosis: number
  unidad: UnidadMedida
  /** "2026-12-20", sin hora */
  fechaAplicacion: string
  observaciones: string | null
  registradaPor: string
  creadoEn: string
}

export interface DatosAplicacion {
  productoId: number
  dosis: number
  unidad: UnidadMedida
  fechaAplicacion: string
  observaciones: string | null
}
