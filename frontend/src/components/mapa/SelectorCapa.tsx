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
    <div className="absolute top-3 right-3 z-[1000] flex gap-1 rounded-lg border bg-background p-1 text-[13px] shadow-md" role="group" aria-label="Mapa de fondo">
      {opciones.map((o) => (
        <button
          key={o.valor}
          type="button"
          onClick={() => onCambiar(o.valor)}
          aria-pressed={capa === o.valor}
          className={cn('min-h-9 rounded-md px-3 font-semibold transition-colors', capa === o.valor ? 'bg-primary text-primary-foreground' : 'text-foreground hover:bg-muted')}
        >
          {o.texto}
        </button>
      ))}
    </div>
  )
}
