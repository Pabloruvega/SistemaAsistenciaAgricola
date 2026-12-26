import { Link } from 'react-router'
import { buttonVariants } from '@/components/ui/button'

/** Con sesión pero sin el rol necesario (RNF09). */
export function SinPermisoPage() {
  return (
    <Mensaje
      titulo="No tenés permiso para ver esta página"
      texto="Si creés que es un error, consultá con el administrador del sistema."
    />
  )
}

/** Cualquier dirección que no exista. */
export function NoEncontradaPage() {
  return <Mensaje titulo="Página no encontrada" texto="La dirección que abriste no existe." />
}

function Mensaje({ titulo, texto }: { titulo: string; texto: string }) {
  return (
    <div className="mx-auto grid max-w-md gap-3 py-16 text-center">
      <h1 className="titulo-pantalla text-[1.9rem] sm:text-[2.2rem]">{titulo}</h1>
      <p className="text-sm text-muted-foreground">{texto}</p>
      <Link to="/" className={buttonVariants({ variant: 'outline', className: 'justify-self-center' })}>
        Volver al inicio
      </Link>
    </div>
  )
}
