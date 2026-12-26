/** Catálogo de cultivos. Refleja TipoCultivoDto y VariedadCultivoDto del backend (GET /api/cultivos). */

export type TipoRiego = 'Goteo' | 'Surco'
export type ModalidadSiembra = 'SiembraDirecta' | 'Trasplante'

export const NOMBRE_RIEGO: Record<TipoRiego, string> = { Goteo: 'Goteo', Surco: 'Surco' }
export const NOMBRE_MODALIDAD: Record<ModalidadSiembra, string> = {
  SiembraDirecta: 'Siembra directa',
  Trasplante: 'Trasplante',
}

export const MESES = [
  'enero', 'febrero', 'marzo', 'abril', 'mayo', 'junio',
  'julio', 'agosto', 'septiembre', 'octubre', 'noviembre', 'diciembre',
] as const

export interface VariedadCultivo {
  id: number
  nombre: string
  obtentor: string | null
  cicloVegetativoDias: number
  /** false: el ciclo informado es el del cultivo (la variedad no tiene dato propio). */
  cicloPropio: boolean
  variacionCicloDias: number
  rendimientoTipicoKgHa: number
  rendimientoPropio: boolean
}

export interface TipoCultivo {
  id: number
  nombre: string
  nombreCientifico: string | null
  cicloVegetativoDias: number
  variacionCicloDias: number
  distanciaEntreSurcosCm: number
  distanciaEntrePlantasCm: number
  hilerasPorBordo: number
  riegoRecomendado: TipoRiego
  distanciaEntreGoterosCm: number | null
  lineasCintaPorBordo: number | null
  pesoMilSemillasG: number | null
  poderGerminativoPct: number | null
  rendimientoTipicoKgHa: number
  mesesInicioValidos: number[]
  variedades: VariedadCultivo[]
}
