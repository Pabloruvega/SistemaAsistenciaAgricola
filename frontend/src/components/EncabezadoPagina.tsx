import type { ReactNode } from 'react'
import { Link } from 'react-router'
import { ArrowLeft } from 'lucide-react'

interface Props {
  titulo: ReactNode
  /** Etiqueta chica en mayúsculas arriba del título (por ejemplo, "ADMINISTRACIÓN"). */
  etiqueta?: ReactNode
  descripcion?: ReactNode
  /** Enlace "volver" arriba del título. */
  volver?: { a: string; texto: string }
  /** Botones a la derecha (en el celular quedan debajo). */
  acciones?: ReactNode
}

/** Encabezado común de las pantallas con sesión: etiqueta, título en serif, descripción y acciones. */
export function EncabezadoPagina({ titulo, etiqueta, descripcion, volver, acciones }: Props) {
  return (
    <div className="flex flex-wrap items-end justify-between gap-4">
      <div className="grid min-w-0 gap-1.5">
        {volver && (
          <Link
            to={volver.a}
            className="inline-flex min-h-8 items-center gap-1.5 justify-self-start text-sm font-semibold text-primary underline-offset-4 hover:underline"
          >
            <ArrowLeft className="size-4" aria-hidden="true" />
            {volver.texto}
          </Link>
        )}
        {etiqueta && <p className="etiqueta-seccion">{etiqueta}</p>}
        <h1 className="titulo-pantalla">{titulo}</h1>
        {descripcion && <div className="text-[15px] text-muted-foreground">{descripcion}</div>}
      </div>
      {acciones && <div className="flex flex-wrap gap-2.5">{acciones}</div>}
    </div>
  )
}
