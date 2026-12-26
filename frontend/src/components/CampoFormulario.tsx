import { useId, useState, type ComponentProps } from 'react'
import { Eye, EyeOff } from 'lucide-react'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { cn } from '@/lib/utils'

interface Props extends ComponentProps<'input'> {
  etiqueta: string
  /** Mensaje de error del campo (por ejemplo, el que devuelve la validación del backend). */
  error?: string
  /** Texto de ayuda debajo del campo, cuando no hay error. */
  ayuda?: string
  /** Solo para contraseñas: agrega un botón para ver lo que se escribió (útil al tipear en el celular). */
  mostrarOcultar?: boolean
}

/** Etiqueta + campo + error/ayuda, con la accesibilidad resuelta (aria-invalid, aria-describedby). */
export function CampoFormulario({ etiqueta, error, ayuda, id, mostrarOcultar, type, className, ...props }: Props) {
  const idGenerado = useId()
  const idCampo = id ?? idGenerado
  const idDescripcion = `${idCampo}-descripcion`
  const descripcion = error ?? ayuda
  const [visible, setVisible] = useState(false)
  const conBoton = mostrarOcultar && type === 'password'

  const campo = (
    <Input
      id={idCampo}
      type={conBoton && visible ? 'text' : type}
      aria-invalid={error ? true : undefined}
      aria-describedby={descripcion ? idDescripcion : undefined}
      className={cn(conBoton && 'pr-12', className)}
      {...props}
    />
  )

  return (
    <div className="grid gap-2">
      <Label htmlFor={idCampo}>{etiqueta}</Label>
      {conBoton ? (
        <div className="relative">
          {campo}
          <button
            type="button"
            onClick={() => setVisible((v) => !v)}
            aria-pressed={visible}
            aria-controls={idCampo}
            title={visible ? 'Ocultar lo escrito' : 'Ver lo escrito'}
            className="absolute top-1/2 right-1 grid size-10 -translate-y-1/2 place-items-center rounded-md text-muted-foreground outline-none hover:text-foreground focus-visible:ring-3 focus-visible:ring-ring/50"
          >
            {visible ? <EyeOff className="size-[18px]" aria-hidden="true" /> : <Eye className="size-[18px]" aria-hidden="true" />}
            <span className="sr-only">Ver lo escrito</span>
          </button>
        </div>
      ) : (
        campo
      )}
      {descripcion && (
        <p id={idDescripcion} className={error ? 'text-[13px] font-medium text-destructive' : 'text-[13px] text-muted-foreground'}>
          {descripcion}
        </p>
      )}
    </div>
  )
}
