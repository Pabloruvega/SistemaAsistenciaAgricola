import { cn } from '@/lib/utils'
import { HAY_SATELITE, type CapaBase } from '@/components/mapa/configuracion'

/** Botones Satélite / Calles, superpuestos en la esquina del mapa. */
export function SelectorCapa({ capa, onCambiar }: { capa: CapaBase; onCambiar: (c: CapaBase) => void }) {
  if (!HAY_SATELITE) return null
  const opciones: { valor: CapaBase; texto: string }[] = [
    { valor: 'satelite', texto: 'Satélite' },
    { valor: 'calles', texto: 'Calles' },
  ]
  return (
    <div className="absolute right-2 top-2 z-[1000] flex overflow-hidden rounded-md border bg-background text-xs shadow-sm" role="group" aria-label="Mapa de fondo">
      {opciones.map((o) => (
        <button
          key={o.valor}
          type="button"
          onClick={() => onCambiar(o.valor)}
          aria-pressed={capa === o.valor}
          className={cn('px-2.5 py-1.5 transition-colors', capa === o.valor ? 'bg-primary text-primary-foreground' : 'hover:bg-muted')}
        >
          {o.texto}
        </button>
      ))}
    </div>
  )
}
