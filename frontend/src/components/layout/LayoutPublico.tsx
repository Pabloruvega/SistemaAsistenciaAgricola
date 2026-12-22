import { Outlet } from 'react-router'
import { Sprout } from 'lucide-react'

/**
 * Marco de las pantallas sin sesión (login, activación, recuperación):
 * el nombre del sistema arriba y la tarjeta de cada pantalla centrada.
 * Para cambiar el logo o el fondo de todas estas pantallas, se edita solo este archivo.
 */
export function LayoutPublico() {
  return (
    <div className="flex min-h-svh flex-col items-center justify-center gap-6 bg-muted/40 px-4 py-10">
      <div className="flex items-center gap-2 text-lg font-semibold">
        <Sprout className="size-6 text-green-700" aria-hidden="true" />
        Sistema de Asistencia Agrícola
      </div>
      <main className="w-full max-w-sm">
        <Outlet />
      </main>
    </div>
  )
}
