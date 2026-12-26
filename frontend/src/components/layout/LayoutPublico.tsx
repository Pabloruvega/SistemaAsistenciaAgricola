import { Outlet } from 'react-router'
import { BotonTema } from '@/components/BotonTema'
import { Marca } from '@/components/Marca'
import fotoGrande from '@/assets/campo.webp'
import fotoChica from '@/assets/campo-chica.webp'

/**
 * Marco de las pantallas sin sesión (login, activación, recuperación).
 * Escritorio: foto del campo a la izquierda y el formulario a la derecha.
 * Celular: la foto queda como una franja arriba, para que el formulario entre sin desplazarse.
 * Para cambiar la foto o el lema de todas estas pantallas, se edita solo este archivo.
 */
export function LayoutPublico() {
  return (
    <div className="flex min-h-svh flex-col bg-background lg:flex-row">
      <aside className="relative flex h-36 shrink-0 flex-col justify-between overflow-hidden p-5 text-white sm:h-44 lg:h-auto lg:w-1/2 lg:p-10">
        {/* Foto decorativa: alt vacío para que el lector de pantalla no la anuncie */}
        <img
          src={fotoGrande}
          srcSet={`${fotoChica} 800w, ${fotoGrande} 1248w`}
          sizes="(min-width: 1024px) 50vw, 100vw"
          alt=""
          className="absolute inset-0 size-full object-cover object-[center_60%]"
        />
        <div className="absolute inset-0 bg-gradient-to-b from-black/45 via-black/10 to-black/70" aria-hidden="true" />
        <div className="relative flex items-start justify-between">
          <Marca sobreFoto />
          {/* En el celular el botón de tema va sobre la franja de la foto, para no ocupar lugar del formulario */}
          <BotonTema className="border-white/40 bg-black/25 text-white hover:bg-black/40 hover:text-white lg:hidden dark:bg-black/25" />
        </div>
        <div className="relative hidden max-w-md gap-3.5 lg:grid">
          <p className="text-[11px] font-bold tracking-[0.16em] text-white/90 uppercase">Sistema de Asistencia Agrícola</p>
          <p className="font-serif text-[2.75rem] leading-[1.08] tracking-[-0.04em] text-balance">
            Decisiones más claras. Cultivos más fuertes.
          </p>
        </div>
      </aside>

      <div className="relative flex flex-1 items-center justify-center px-5 py-8 sm:px-8 lg:py-12">
        <BotonTema className="absolute top-4 right-4 hidden lg:inline-flex" />
        <main className="w-full max-w-[400px]">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
