import { useState, type ComponentType } from 'react'
import { NavLink, Outlet, useNavigate } from 'react-router'
import { Calculator, CalendarDays, CloudSun, FlaskConical, House, LogOut, Map as MapIcon, Menu, ShieldCheck, UserRound, Users, X } from 'lucide-react'
import { useAuth } from '@/auth/contextoAuth'
import { BotonTema } from '@/components/BotonTema'
import { Marca } from '@/components/Marca'
import { Button } from '@/components/ui/button'
import { cn } from '@/lib/utils'
import { NOMBRE_VISIBLE_ROL, ROLES, ROLES_ADMINISTRACION, type Rol } from '@/types/usuario'

type Icono = ComponentType<{ className?: string; 'aria-hidden'?: boolean | 'true' }>

interface ItemMenu {
  ruta: string
  texto: string
  icono: Icono
  /** Si se indica, el ítem solo se muestra a esos roles. */
  roles?: Rol[]
  /** Funcionalidad de una fase siguiente: se muestra deshabilitada con la etiqueta "Pronto". */
  pronto?: boolean
}

/** Menú principal, en dos grupos. Las fases siguientes habilitan Ciclos y Clima (sacándoles "pronto"). */
const GRUPOS: { titulo: string; items: ItemMenu[] }[] = [
  {
    titulo: 'Campo',
    items: [
      { ruta: '/', texto: 'Inicio', icono: House },
      { ruta: '/lotes', texto: 'Lotes', icono: MapIcon },
      { ruta: '/simulador', texto: 'Simulador de bordos', icono: Calculator },
      { ruta: '/ciclos', texto: 'Ciclos', icono: CalendarDays, pronto: true },
      { ruta: '/clima', texto: 'Clima y alertas', icono: CloudSun, pronto: true },
    ],
  },
  {
    titulo: 'Administración',
    items: [
      { ruta: '/usuarios', texto: 'Usuarios', icono: Users, roles: ROLES_ADMINISTRACION },
      { ruta: '/productos', texto: 'Catálogo de productos', icono: FlaskConical, roles: [ROLES.SuperAdministrador] },
      { ruta: '/auditoria', texto: 'Auditoría', icono: ShieldCheck, roles: [ROLES.SuperAdministrador] },
    ],
  },
]

/** Hasta dos iniciales del nombre, para el círculo del usuario. */
function iniciales(nombre: string) {
  return nombre
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((p) => p[0]?.toUpperCase())
    .join('')
}

function Pronto() {
  return <span className="ml-auto rounded-full bg-muted px-2 py-0.5 text-[11px] font-medium text-foreground/75">Pronto</span>
}

/** Marco de las pantallas con sesión: menú lateral (escritorio) o barra inferior (celular). */
export function LayoutPrivado() {
  const { usuario, tieneRol, cerrarSesion } = useAuth()
  const navegar = useNavigate()
  const [masAbierto, setMasAbierto] = useState(false)

  const salir = () => {
    setMasAbierto(false)
    cerrarSesion()
    navegar('/login', { replace: true })
  }

  const grupos = GRUPOS.map((g) => ({ ...g, items: g.items.filter((i) => !i.roles || tieneRol(...i.roles)) })).filter(
    (g) => g.items.length > 0,
  )
  const administracion = grupos.find((g) => g.titulo === 'Administración')?.items ?? []
  const nombre = usuario?.nombreCompleto ?? ''
  const rol = usuario ? NOMBRE_VISIBLE_ROL[usuario.rol] : ''

  const claseItem = ({ isActive }: { isActive: boolean }) =>
    cn(
      'flex min-h-11 items-center gap-3 rounded-lg px-3 text-sm transition-colors',
      isActive ? 'bg-accent font-semibold text-accent-foreground' : 'font-medium text-foreground/85 hover:bg-muted',
    )

  return (
    <div className="min-h-svh bg-background lg:flex">
      {/* ---------- Escritorio: menú lateral ---------- */}
      <aside className="sticky top-0 hidden h-svh w-[264px] shrink-0 flex-col gap-7 border-r bg-sidebar px-4 py-6 lg:flex">
        <div className="px-2">
          <Marca />
        </div>
        <nav aria-label="Menú principal" className="grid gap-6">
          {grupos.map((grupo) => (
            <div key={grupo.titulo} className="grid gap-1">
              <p className="etiqueta-seccion mb-1.5 px-3">{grupo.titulo}</p>
              {grupo.items.map((item) =>
                item.pronto ? (
                  <span key={item.ruta} aria-disabled="true" className="flex min-h-11 items-center gap-3 px-3 text-sm text-muted-foreground">
                    <item.icono className="size-[18px]" aria-hidden="true" />
                    {item.texto}
                    <Pronto />
                  </span>
                ) : (
                  <NavLink key={item.ruta} to={item.ruta} end={item.ruta === '/'} className={claseItem}>
                    <item.icono className="size-[18px]" aria-hidden="true" />
                    {item.texto}
                  </NavLink>
                ),
              )}
            </div>
          ))}
        </nav>

        <div className="mt-auto grid gap-2">
          <NavLink
            to="/perfil"
            aria-label={`Mi perfil: ${nombre}, ${rol}`}
            className={({ isActive }) =>
              cn(
                'flex items-center gap-2.5 rounded-xl border p-2.5 transition-colors hover:bg-muted',
                isActive && 'border-primary/50 bg-accent',
              )
            }
          >
            <span className="grid size-9 shrink-0 place-items-center rounded-full bg-primary text-[13px] font-bold text-primary-foreground" aria-hidden="true">
              {iniciales(nombre)}
            </span>
            <span className="grid min-w-0 leading-tight">
              <span className="truncate text-sm font-semibold">{nombre}</span>
              <span className="truncate text-xs text-muted-foreground">{rol}</span>
            </span>
          </NavLink>
          <div className="flex gap-2">
            <BotonTema />
            <Button variant="outline" className="flex-1" onClick={salir}>
              <LogOut aria-hidden="true" />
              Salir
            </Button>
          </div>
        </div>
      </aside>

      {/* ---------- Celular: encabezado ---------- */}
      <header className="sticky top-0 z-[1100] flex items-center justify-between border-b bg-sidebar px-4 py-2.5 lg:hidden">
        <Marca compacta />
        <div className="flex items-center gap-2">
          <BotonTema />
          <NavLink
            to="/perfil"
            aria-label={`Mi perfil: ${nombre}`}
            className="grid size-11 place-items-center rounded-full bg-primary text-[13px] font-bold text-primary-foreground"
          >
            <span aria-hidden="true">{iniciales(nombre)}</span>
          </NavLink>
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl min-w-0 flex-1 px-4 pt-6 pb-28 sm:px-6 lg:px-12 lg:pt-10 lg:pb-12">
        <Outlet />
      </main>

      {/* ---------- Celular: panel "Más" ---------- */}
      {masAbierto && (
        <div className="fixed inset-0 z-[1200] lg:hidden" onKeyDown={(e) => e.key === 'Escape' && setMasAbierto(false)}>
          <button type="button" aria-label="Cerrar menú" className="absolute inset-0 bg-foreground/40" onClick={() => setMasAbierto(false)} />
          <nav
            id="menu-mas"
            aria-label="Más opciones"
            className="absolute inset-x-3 bottom-[88px] grid gap-1 rounded-2xl border bg-popover p-3 shadow-xl"
          >
            <NavLink to="/perfil" className={claseItem} onClick={() => setMasAbierto(false)}>
              <UserRound className="size-[18px]" aria-hidden="true" />
              Mi perfil
            </NavLink>
            <NavLink to="/simulador" className={claseItem} onClick={() => setMasAbierto(false)}>
              <Calculator className="size-[18px]" aria-hidden="true" />
              Simulador de bordos
            </NavLink>
            {administracion.map((item) => (
              <NavLink key={item.ruta} to={item.ruta} className={claseItem} onClick={() => setMasAbierto(false)}>
                <item.icono className="size-[18px]" aria-hidden="true" />
                {item.texto}
              </NavLink>
            ))}
            <span aria-disabled="true" className="flex min-h-11 items-center gap-3 px-3 text-sm text-muted-foreground">
              <CalendarDays className="size-[18px]" aria-hidden="true" />
              Ciclos
              <Pronto />
            </span>
            <Button variant="outline" className="mt-1" onClick={salir}>
              <LogOut aria-hidden="true" />
              Salir
            </Button>
          </nav>
        </div>
      )}

      {/* ---------- Celular: barra inferior ---------- */}
      <nav
        aria-label="Menú principal"
        className="fixed inset-x-0 bottom-0 z-[1100] grid grid-cols-4 border-t bg-sidebar px-1.5 pt-1.5 pb-[max(0.75rem,env(safe-area-inset-bottom))] lg:hidden"
      >
        {[
          { ruta: '/', texto: 'Inicio', icono: House },
          { ruta: '/lotes', texto: 'Lotes', icono: MapIcon },
        ].map((item) => (
          <NavLink
            key={item.ruta}
            to={item.ruta}
            end={item.ruta === '/'}
            className={({ isActive }) =>
              cn(
                'group flex min-h-14 flex-col items-center justify-center gap-1 text-xs',
                isActive ? 'font-semibold text-accent-foreground' : 'text-foreground/80',
              )
            }
          >
            <span className="grid rounded-full px-4 py-1 group-aria-[current=page]:bg-accent">
              <item.icono className="size-5" aria-hidden="true" />
            </span>
            {item.texto}
          </NavLink>
        ))}
        <span aria-disabled="true" className="flex min-h-14 flex-col items-center justify-center gap-1 text-xs text-muted-foreground">
          <span className="grid px-4 py-1">
            <CloudSun className="size-5" aria-hidden="true" />
          </span>
          Clima<span className="sr-only"> (próximamente)</span>
        </span>
        <button
          type="button"
          aria-expanded={masAbierto}
          aria-controls="menu-mas"
          onClick={() => setMasAbierto((v) => !v)}
          className={cn('flex min-h-14 flex-col items-center justify-center gap-1 text-xs', masAbierto ? 'font-semibold text-accent-foreground' : 'text-foreground/80')}
        >
          <span className={cn('grid rounded-full px-4 py-1', masAbierto && 'bg-accent')}>
            {masAbierto ? <X className="size-5" aria-hidden="true" /> : <Menu className="size-5" aria-hidden="true" />}
          </span>
          Más
        </button>
      </nav>
    </div>
  )
}
