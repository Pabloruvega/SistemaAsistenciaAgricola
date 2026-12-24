import { useEffect, useId, useRef, type ReactNode } from 'react'
import { Button } from '@/components/ui/button'

/**
 * RNF16: confirmación explícita antes de una acción irreversible.
 * Usa el elemento <dialog> nativo del navegador: bloquea el resto de la página, se cierra con Escape
 * y mantiene el foco dentro del diálogo (accesible con teclado, RNF18).
 */
interface Props {
  abierto: boolean
  titulo: string
  children: ReactNode
  textoConfirmar: string
  procesando?: boolean
  onConfirmar: () => void
  onCancelar: () => void
}

export function DialogoConfirmacion({ abierto, titulo, children, textoConfirmar, procesando, onConfirmar, onCancelar }: Props) {
  const ref = useRef<HTMLDialogElement>(null)
  const idTitulo = useId()

  useEffect(() => {
    const dialogo = ref.current
    if (!dialogo) return
    if (abierto && !dialogo.open) dialogo.showModal()
    if (!abierto && dialogo.open) dialogo.close()
  }, [abierto])

  return (
    <dialog
      ref={ref}
      aria-labelledby={idTitulo}
      onCancel={(e) => {
        e.preventDefault() // Escape: lo maneja React para mantener el estado sincronizado
        if (!procesando) onCancelar()
      }}
      className="m-auto w-[min(92vw,28rem)] rounded-xl border bg-background p-0 text-foreground shadow-lg backdrop:bg-black/40"
    >
      <div className="grid gap-4 p-5">
        <h2 id={idTitulo} className="text-lg font-semibold">
          {titulo}
        </h2>
        <div className="grid gap-2 text-sm text-muted-foreground">{children}</div>
        <div className="flex justify-end gap-2">
          <Button type="button" variant="outline" onClick={onCancelar} disabled={procesando} autoFocus>
            Cancelar
          </Button>
          <Button type="button" variant="destructive" onClick={onConfirmar} disabled={procesando}>
            {procesando ? 'Procesando…' : textoConfirmar}
          </Button>
        </div>
      </div>
    </dialog>
  )
}
