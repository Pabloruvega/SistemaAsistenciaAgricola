/** Clima y alertas (Fase 4). Refleja PronosticoLoteDto, AlertaClimaticaDto, PreferenciaAlertaDto y EstadoServicioClima. */

export type EventoClimatico = 'Helada' | 'CalorExtremo' | 'LluviaIntensa' | 'VientoFuerte'

export const EVENTOS: EventoClimatico[] = ['Helada', 'CalorExtremo', 'LluviaIntensa', 'VientoFuerte']

export const NOMBRE_EVENTO: Record<EventoClimatico, string> = {
  Helada: 'Helada',
  CalorExtremo: 'Calor extremo',
  LluviaIntensa: 'Lluvia intensa',
  VientoFuerte: 'Viento fuerte',
}

export const UNIDAD_EVENTO: Record<EventoClimatico, string> = {
  Helada: '°C',
  CalorExtremo: '°C',
  LluviaIntensa: 'mm',
  VientoFuerte: 'km/h',
}

export interface DiaPronostico {
  /** "2026-12-28", sin hora */
  fecha: string
  minimaC: number
  maximaC: number
  precipitacionMm: number | null
  rafagaMaximaKmh: number | null
}

export interface Riesgo {
  evento: EventoClimatico
  fecha: string
  valorPronosticado: number
  umbral: number
}

export interface PronosticoLote {
  loteId: number
  latitud: number
  longitud: number
  /** "Open-Meteo" u "OpenWeatherMap": la pantalla lo cita por la licencia de los datos */
  proveedor: string
  dias: DiaPronostico[]
  /** null si el lote no tiene ciclo activo: entonces solo se evalúan lluvia y viento */
  cultivo: string | null
  umbralHeladaC: number | null
  umbralCalorC: number | null
  umbralLluviaMm: number
  umbralVientoKmh: number
  riesgos: Riesgo[]
}

export interface AlertaClimatica {
  id: number
  evento: EventoClimatico
  titulo: string
  fechaEvento: string
  valorPronosticado: number
  umbral: number
  unidad: string
  accionRecomendada: string
  proveedor: string
  detectadaEn: string
  emailEnviadoEn: string | null
}

export interface PreferenciaAlerta {
  evento: EventoClimatico
  titulo: string
  email: boolean
  push: boolean
}

export interface EstadoServicioClima {
  disponible: boolean
  caidoDesde: string | null
  ultimaVerificacion: string | null
}
