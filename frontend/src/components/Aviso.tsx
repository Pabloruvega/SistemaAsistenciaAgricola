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
  exito: { clase: 'border-exito-foreground/20 bg-exito text-exito-foreground', Icono: CircleCheckIcon },
  info: { clase: 'border-border bg-muted text-foreground', Icono: InfoIcon },
  advertencia: { clase: 'border-advertencia-foreground/20 bg-advertencia text-advertencia-foreground', Icono: TriangleAlertIcon },
  error: { clase: 'border-destructive/25 bg-error-suave text-destructive', Icono: OctagonXIcon },
}

export function Aviso({ tipo, children, className }: { tipo: Tipo; children: ReactNode; className?: string }) {
  const { clase, Icono } = estilos[tipo]
  return (
    <div
      role={tipo === 'error' || tipo === 'advertencia' ? 'alert' : 'status'}
      className={cn('flex items-start gap-2.5 rounded-lg border px-3.5 py-3 text-sm leading-relaxed', clase, className)}
    >
      <Icono className="mt-0.5 size-4 shrink-0" aria-hidden="true" />
      <div>{children}</div>
    </div>
  )
}
