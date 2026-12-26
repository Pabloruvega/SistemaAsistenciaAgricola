import type { Insumos, Marco } from '@/types/ciclo'
import { MESES, type ModalidadSiembra, type TipoCultivo, type TipoRiego } from '@/types/cultivo'

/**
 * Simulador de bordos en el cliente (RF11, RNF02: recálculo en menos de 500 ms sin llamar al servidor).
 *
 * Es una copia de CalculadoraInsumos y RecomendacionesCultivo del dominio del backend: mismas fórmulas,
 * mismos redondeos y mismos mensajes. Si cambian allá, hay que cambiarlas acá (y al revés).
 *
 * Fórmulas (D y d en metros, S en hectáreas):
 *   L_ha    = 10 000 / D                 metros de bordo por hectárea
 *   P_ha    = L_ha * hileras / d         plantas por hectárea
 *   P_total = P_ha * S
 *   Cinta   = L_ha * lineasCinta * S     (riego por goteo)
 *   Surco   = L_ha * S                   (riego por surco)
 *   kg      = P_total / (PG / 100) * PMS / 1 000 000   (siembra directa)
 * No descuenta cabeceras ni caminos internos: es una estimación levemente por exceso.
 */

/**
 * Redondeo igual al de .NET (Math.Round con decimales usa "redondeo bancario": un 5 exacto va al par).
 * Ejemplo: 2,5 → 2 y 3,5 → 4. El margen absorbe los errores de coma flotante de JavaScript.
 */
export function redondear(valor: number, decimales = 0): number {
  const factor = 10 ** decimales
  const x = valor * factor
  const piso = Math.floor(x)
  const resto = x - piso
  const margen = 1e-9 * Math.max(1, Math.abs(x))
  let entero: number
  if (Math.abs(resto - 0.5) <= margen) entero = piso % 2 === 0 ? piso : piso + 1
  else entero = Math.round(x)
  return entero / factor
}

/** Mismas validaciones que MarcoPlantacion y CalculadoraInsumos. Devuelve el primer problema, o null. */
export function validarEscenario(superficieHa: number, marco: Marco, riego: TipoRiego): string | null {
  if (!(superficieHa > 0)) return 'La superficie debe ser mayor que cero.'
  if (!(marco.distanciaEntreSurcosCm > 0)) return 'La distancia entre surcos debe ser mayor que cero.'
  if (!(marco.distanciaEntrePlantasCm > 0)) return 'La distancia entre plantas debe ser mayor que cero.'
  if (!Number.isInteger(marco.hilerasPorBordo) || marco.hilerasPorBordo < 1)
    return 'El bordo debe tener al menos una hilera de plantas.'
  if (riego === 'Goteo' && ![1, 2].includes(marco.lineasCintaPorBordo))
    return 'Con riego por goteo, las líneas de cinta por bordo deben ser 1 o 2.'
  return null
}

/** Calcula los insumos. Llamar después de validarEscenario: con datos inválidos el resultado no tiene sentido. */
export function calcularInsumos(
  superficieHa: number,
  marco: Marco,
  riego: TipoRiego,
  modalidad: ModalidadSiembra,
  pesoMilSemillasG: number | null,
  poderGerminativoPct: number | null,
): Insumos {
  const distanciaSurcosM = marco.distanciaEntreSurcosCm / 100
  const distanciaPlantasM = marco.distanciaEntrePlantasCm / 100

  const metrosBordoPorHa = 10_000 / distanciaSurcosM
  const plantasPorHa = (metrosBordoPorHa * marco.hilerasPorBordo) / distanciaPlantasM
  const plantasTotales = plantasPorHa * superficieHa

  let kgSemilla: number | null = null
  if (modalidad === 'SiembraDirecta' && pesoMilSemillasG && pesoMilSemillasG > 0 && poderGerminativoPct && poderGerminativoPct > 0) {
    const semillasNecesarias = plantasTotales / (poderGerminativoPct / 100)
    kgSemilla = (semillasNecesarias * pesoMilSemillasG) / 1_000_000
  }

  return {
    metrosBordoPorHa: redondear(metrosBordoPorHa),
    plantasPorHa: redondear(plantasPorHa),
    plantasTotales: redondear(plantasTotales),
    kgSemillaTotal: kgSemilla === null ? null : redondear(kgSemilla, 2),
    metrosCintaTotal: riego === 'Goteo' ? redondear(metrosBordoPorHa * marco.lineasCintaPorBordo * superficieHa) : null,
    metrosSurcoTotal: riego === 'Surco' ? redondear(metrosBordoPorHa * superficieHa) : null,
  }
}

/** Tipo de cinta recomendado: en esta versión, por la distancia entre goteros del cultivo. */
export function recomendarCinta(cultivo: TipoCultivo, riego: TipoRiego): string | null {
  if (riego !== 'Goteo' || cultivo.distanciaEntreGoterosCm === null) return null
  return `Cinta con goteros cada ${formatoNumero(cultivo.distanciaEntreGoterosCm, 2)} cm`
}

/** Advertencias del escenario (no impiden guardar). mesInicio null = no se controla. */
export function advertencias(
  cultivo: TipoCultivo,
  riego: TipoRiego,
  modalidad: ModalidadSiembra,
  mesInicio: number | null = null,
): string[] {
  const lista: string[] = []
  if (riego !== cultivo.riegoRecomendado)
    lista.push(`El riego recomendado para ${cultivo.nombre} es por ${cultivo.riegoRecomendado === 'Goteo' ? 'goteo' : 'surco'}.`)
  if (modalidad === 'SiembraDirecta' && (cultivo.pesoMilSemillasG === null || cultivo.poderGerminativoPct === null))
    lista.push('Faltan el peso de mil semillas o el poder germinativo del cultivo: no se pueden calcular los kg de semilla.')
  if (mesInicio !== null && mesInicio >= 1 && mesInicio <= 12 && !esMesValido(cultivo, mesInicio)) {
    const mes = MESES[mesInicio - 1]
    lista.push(
      `${mes.charAt(0).toUpperCase()}${mes.slice(1)} está fuera de los meses de inicio recomendados para ` +
        `${cultivo.nombre} (${enumerar(cultivo.mesesInicioValidos.map((m) => MESES[m - 1]))}).`,
    )
  }
  return lista
}

/** Sin meses cargados, cualquier mes es válido (igual que TipoCultivo.EsMesDeInicioValido). */
export const esMesValido = (cultivo: TipoCultivo, mes: number) =>
  cultivo.mesesInicioValidos.length === 0 || cultivo.mesesInicioValidos.includes(mes)

/** "marzo", "marzo y abril", "marzo, abril y mayo". */
export function enumerar(items: readonly string[]): string {
  if (items.length <= 1) return items[0] ?? ''
  return `${items.slice(0, -1).join(', ')} y ${items[items.length - 1]}`
}

const formatos = new Map<number, Intl.NumberFormat>()
/** Número con separadores de Argentina: 13.333 / 2,5. */
export function formatoNumero(valor: number, maximoDecimales = 0): string {
  let f = formatos.get(maximoDecimales)
  if (!f) {
    f = new Intl.NumberFormat('es-AR', { maximumFractionDigits: maximoDecimales })
    formatos.set(maximoDecimales, f)
  }
  return f.format(valor)
}
