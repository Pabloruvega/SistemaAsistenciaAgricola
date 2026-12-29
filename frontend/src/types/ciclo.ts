import type { ModalidadSiembra, TipoRiego } from '@/types/cultivo'

/** Ciclo productivo. Refleja CicloDto, ConfiguracionCicloDto, MarcoDto e InsumosDto del backend. */

export type EstadoCiclo = 'Planificado' | 'EnCurso' | 'Cosechado'

export const NOMBRE_ESTADO: Record<EstadoCiclo, string> = {
  Planificado: 'Planificado',
  EnCurso: 'En curso',
  Cosechado: 'Cosechado',
}

export interface Marco {
  distanciaEntreSurcosCm: number
  distanciaEntrePlantasCm: number
  hilerasPorBordo: number
  lineasCintaPorBordo: number
}

export interface Insumos {
  metrosBordoPorHa: number
  plantasPorHa: number
  plantasTotales: number
  kgSemillaTotal: number | null
  metrosCintaTotal: number | null
  metrosSurcoTotal: number | null
}

export interface ConfiguracionCiclo extends Marco {
  tipoCultivoId: number
  cultivo: string
  variedadCultivoId: number | null
  variedad: string | null
  modalidad: ModalidadSiembra
  mesEstimadoInicio: number
  riego: TipoRiego
  anchoBordoCm: number
}

export interface Ciclo {
  id: number
  loteId: number
  estado: EstadoCiclo
  /** Fechas sin hora, "2026-10-15". */
  fechaSiembra: string | null
  fechaEstimadaCosecha: string | null
  variacionCosechaDias: number | null
  rendimientoProyectadoKg: number | null
  /** RF17: rendimiento típico ajustado por la densidad real de plantas */
  rendimientoProyectadoKgHa: number
  superficieHectareas: number
  configuracion: ConfiguracionCiclo
  insumos: Insumos
  recomendacionCinta: string | null
  advertencias: string[]
  puedeEditar: boolean
  creadoEn: string
  actualizadoEn: string
}

/** Lo que se envía al planificar o modificar la configuración. */
export interface DatosConfiguracion {
  tipoCultivoId: number
  variedadCultivoId: number | null
  modalidad: ModalidadSiembra
  mesEstimadoInicio: number
  marco: Marco
  riego: TipoRiego
}

/** RF16: fecha de cosecha corregida por temperatura. Refleja EstimacionCosechaDto. */
export type ResultadoEstimacionCosecha = 'SinSiembra' | 'PocosDatos' | 'SinClima' | 'SinReferencia' | 'Ajustada'

export interface EstimacionCosecha {
  fechaBase: string | null
  fechaEstimada: string | null
  variacionDias: number | null
  /** positivo = más tarde que la fecha base */
  ajusteDias: number
  temperaturaMediaC: number | null
  temperaturaNormalC: number | null
  diasConDatos: number
  resultado: ResultadoEstimacionCosecha
  mensaje: string
}
