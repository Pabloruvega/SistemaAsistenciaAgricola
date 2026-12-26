import type { DatosConfiguracion, Marco } from '@/types/ciclo'
import type { ModalidadSiembra, TipoCultivo, TipoRiego } from '@/types/cultivo'

/**
 * Estado del formulario de cultivo, compartido por el simulador y la configuración del ciclo.
 * Los números se guardan como texto para que el usuario pueda borrar y escribir sin que el campo salte.
 */
export interface Escenario {
  tipoCultivoId: number
  variedadCultivoId: number | null
  modalidad: ModalidadSiembra
  mesEstimadoInicio: number
  riego: TipoRiego
  distanciaEntreSurcosCm: string
  distanciaEntrePlantasCm: string
  hilerasPorBordo: string
  lineasCintaPorBordo: string
}

/** Modalidad sugerida: trasplante si el cultivo no tiene peso de mil semillas (se implanta con plantines). */
const modalidadSugerida = (c: TipoCultivo): ModalidadSiembra => (c.pesoMilSemillasG === null ? 'Trasplante' : 'SiembraDirecta')

/** Primer mes recomendado del cultivo o, si no tiene, el mes actual. */
const mesSugerido = (c: TipoCultivo) => c.mesesInicioValidos[0] ?? new Date().getMonth() + 1

/** Líneas de cinta para un riego: 0 con surco; con goteo, las recomendadas del cultivo o 1. */
export const lineasPara = (c: TipoCultivo, riego: TipoRiego) => (riego === 'Surco' ? 0 : (c.lineasCintaPorBordo ?? 1))

/** HU-09: al elegir un cultivo, se precargan sus valores recomendados (igual que ConfiguracionCultivo en el backend). */
export function escenarioRecomendado(c: TipoCultivo): Escenario {
  return {
    tipoCultivoId: c.id,
    variedadCultivoId: null,
    modalidad: modalidadSugerida(c),
    mesEstimadoInicio: mesSugerido(c),
    riego: c.riegoRecomendado,
    distanciaEntreSurcosCm: String(c.distanciaEntreSurcosCm),
    distanciaEntrePlantasCm: String(c.distanciaEntrePlantasCm),
    hilerasPorBordo: String(c.hilerasPorBordo),
    lineasCintaPorBordo: String(lineasPara(c, c.riegoRecomendado)),
  }
}

/** Convierte un texto del formulario en número; acepta coma decimal ("1,5"). NaN si no es un número. */
export function aNumero(texto: string): number {
  const limpio = texto.trim().replace(',', '.')
  return limpio === '' ? Number.NaN : Number(limpio)
}

export function marcoDe(e: Escenario): Marco {
  return {
    distanciaEntreSurcosCm: aNumero(e.distanciaEntreSurcosCm),
    distanciaEntrePlantasCm: aNumero(e.distanciaEntrePlantasCm),
    hilerasPorBordo: aNumero(e.hilerasPorBordo),
    lineasCintaPorBordo: e.riego === 'Surco' ? 0 : aNumero(e.lineasCintaPorBordo),
  }
}

export function datosConfiguracion(e: Escenario): DatosConfiguracion {
  return {
    tipoCultivoId: e.tipoCultivoId,
    variedadCultivoId: e.variedadCultivoId,
    modalidad: e.modalidad,
    mesEstimadoInicio: e.mesEstimadoInicio,
    marco: marcoDe(e),
    riego: e.riego,
  }
}
