import type { ReactNode } from 'react'
import { CircleCheckIcon, InfoIcon, OctagonXIcon, TriangleAlertIcon } from 'lucide-react'
import { cn } from '@/lib/utils'

type Tipo = 'exito' | 'info' | 'advertencia' | 'error'

/**
 * RNF15: mensaje dentro de la pantalla, con color e ícono distintos según el tipo,
 * para que éxito, advertencia y error no se confundan (el ícono ayuda si no se distinguen colores).
 * Los avisos que aparecen y desaparecen solos son los "toast" de sonner.
 */
const estilos: Record<Tipo, { clase: string; Icono: typeof InfoIcon }> = {
  exito: { clase: 'border-green-600/30 bg-green-50 text-green-900', Icono: CircleCheckIcon },
  info: { clase: 'border-sky-600/30 bg-sky-50 text-sky-900', Icono: InfoIcon },
  advertencia: { clase: 'border-amber-600/30 bg-amber-50 text-amber-900', Icono: TriangleAlertIcon },
  error: { clase: 'border-destructive/30 bg-destructive/5 text-destructive', Icono: OctagonXIcon },
}

export function Aviso({ tipo, children, className }: { tipo: Tipo; children: ReactNode; className?: string }) {
  const { clase, Icono } = estilos[tipo]
  return (
    <div
      role={tipo === 'error' || tipo === 'advertencia' ? 'alert' : 'status'}
      className={cn('flex items-start gap-2 rounded-lg border px-3 py-2.5 text-sm', clase, className)}
    >
      <Icono className="mt-0.5 size-4 shrink-0" aria-hidden="true" />
      <div>{children}</div>
    </div>
  )
}
