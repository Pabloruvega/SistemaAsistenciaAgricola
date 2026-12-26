import { Sprout } from 'lucide-react'
import { cn } from '@/lib/utils'

/**
 * Logo del sistema: "SAA / CAMPO" con la hoja en un círculo.
 * `sobreFoto` lo pone en blanco para usarlo encima de la foto del campo.
 */
export function Marca({ sobreFoto = false, compacta = false, className }: { sobreFoto?: boolean; compacta?: boolean; className?: string }) {
  return (
    <span className={cn('flex items-center gap-2.5', sobreFoto ? 'text-white' : 'text-primary', className)}>
      <span
        className={cn(
          'grid size-9 place-items-center rounded-full border',
          sobreFoto ? 'border-white/55' : 'border-primary/30',
        )}
        aria-hidden="true"
      >
        <Sprout className="size-[18px]" strokeWidth={1.8} />
      </span>
      <span className={cn('text-[13px] font-bold tracking-[0.14em]', sobreFoto ? 'text-white' : 'text-foreground')}>
        SAA
        {!compacta && <span className={cn('font-normal', sobreFoto ? 'text-white/85' : 'text-muted-foreground')}> / CAMPO</span>}
      </span>
    </span>
  )
}
