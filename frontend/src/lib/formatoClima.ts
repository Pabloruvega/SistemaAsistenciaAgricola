import { formatoNumero } from '@/lib/calculadoraInsumos'
import { UNIDAD_EVENTO, type EventoClimatico } from '@/types/clima'

// Las fechas del pronóstico no tienen hora ("2026-12-28"): se formatean en UTC para que no corran un día.
const diaCorto = new Intl.DateTimeFormat('es-AR', { weekday: 'short', day: 'numeric', month: 'short', timeZone: 'UTC' })
const diaLargo = new Intl.DateTimeFormat('es-AR', { weekday: 'long', day: 'numeric', month: 'long', timeZone: 'UTC' })
// Los instantes (detectada, enviada) sí tienen hora: se muestran en la zona del usuario.
const instante = new Intl.DateTimeFormat('es-AR', { dateStyle: 'medium', timeStyle: 'short' })

const comoUtc = (iso: string) => new Date(`${iso}T00:00:00Z`)

/** "lun, 28 dic" */
export const fechaCorta = (iso: string) => diaCorto.format(comoUtc(iso))
/** "lunes, 28 de diciembre" */
export const fechaLarga = (iso: string) => diaLargo.format(comoUtc(iso))
/** "28 dic 2026, 10:30" */
export const fechaHora = (iso: string) => instante.format(new Date(iso))

/** "1,5 °C", "35 mm", "72 km/h" */
export const valorConUnidad = (valor: number, unidad: string) => `${formatoNumero(valor, 1)} ${unidad}`

/** "mínima de 1,5 °C (umbral 3 °C)": lo que pronostica frente a lo que dispara la alerta. */
export function detalleRiesgo(evento: EventoClimatico, valor: number, umbral: number) {
  const u = UNIDAD_EVENTO[evento]
  const que = { Helada: 'mínima', CalorExtremo: 'máxima', LluviaIntensa: 'lluvia', VientoFuerte: 'ráfagas' }[evento]
  return `${que} de ${valorConUnidad(valor, u)} (umbral ${valorConUnidad(umbral, u)})`
}
