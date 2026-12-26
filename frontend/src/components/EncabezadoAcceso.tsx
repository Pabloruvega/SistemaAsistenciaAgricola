import type { ReactNode } from 'react'

/** Encabezado de las pantallas sin sesión: etiqueta, título en serif y una línea de explicación. */
export function EncabezadoAcceso({ etiqueta, titulo, descripcion }: { etiqueta: string; titulo: string; descripcion?: ReactNode }) {
  return (
    <div className="mb-6 grid gap-2">
      <p className="etiqueta-seccion">{etiqueta}</p>
      <h1 className="font-serif text-[2.1rem] leading-[1.1] font-medium tracking-[-0.04em] sm:text-[2.5rem]">{titulo}</h1>
      {descripcion && <p className="text-[15px] leading-relaxed text-muted-foreground">{descripcion}</p>}
    </div>
  )
}
