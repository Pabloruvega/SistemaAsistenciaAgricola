import { useId, type ComponentProps } from 'react'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'

interface Props extends ComponentProps<'input'> {
  etiqueta: string
  /** Mensaje de error del campo (por ejemplo, el que devuelve la validación del backend). */
  error?: string
  /** Texto de ayuda debajo del campo, cuando no hay error. */
  ayuda?: string
}

/** Etiqueta + campo + error/ayuda, con la accesibilidad resuelta (aria-invalid, aria-describedby). */
export function CampoFormulario({ etiqueta, error, ayuda, id, ...props }: Props) {
  const idGenerado = useId()
  const idCampo = id ?? idGenerado
  const idDescripcion = `${idCampo}-descripcion`
  const descripcion = error ?? ayuda

  return (
    <div className="grid gap-1.5">
      <Label htmlFor={idCampo}>{etiqueta}</Label>
      <Input
        id={idCampo}
        aria-invalid={error ? true : undefined}
        aria-describedby={descripcion ? idDescripcion : undefined}
        {...props}
      />
      {descripcion && (
        <p id={idDescripcion} className={error ? 'text-xs text-destructive' : 'text-xs text-muted-foreground'}>
          {descripcion}
        </p>
      )}
    </div>
  )
}
