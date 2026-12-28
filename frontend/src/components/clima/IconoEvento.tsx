import { CloudRain, Snowflake, ThermometerSun, Wind } from 'lucide-react'
import type { EventoClimatico } from '@/types/clima'

const iconos = { Helada: Snowflake, CalorExtremo: ThermometerSun, LluviaIntensa: CloudRain, VientoFuerte: Wind }

export function IconoEvento({ evento, className }: { evento: EventoClimatico; className?: string }) {
  const Icono = iconos[evento]
  return <Icono className={className ?? 'size-4'} aria-hidden="true" />
}
