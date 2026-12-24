import { NavLink, Outlet, useNavigate } from 'react-router'
import { LogOut, Sprout } from 'lucide-react'
import { useAuth } from '@/auth/contextoAuth'
import { Button } from '@/components/ui/button'
import { cn } from '@/lib/utils'
import { NOMBRE_VISIBLE_ROL, ROLES, ROLES_ADMINISTRACION, type Rol } from '@/types/usuario'

interface ItemMenu {
  ruta: string
  texto: string
  /** Si se indica, el ítem solo se muestra a esos roles. */
  roles?: Rol[]
}

/** Menú principal. Las fases siguientes agregan acá Parcelas, Ciclos, Simulador, etc. */
const MENU: ItemMenu[] = [
  { ruta: '/', texto: 'Inicio' },
  { ruta: '/lotes', texto: 'Lotes' },
  { ruta: '/usuarios', texto: 'Usuarios', roles: ROLES_ADMINISTRACION },
  { ruta: '/auditoria', texto: 'Auditoría', roles: [ROLES.SuperAdministrador] },
  { ruta: '/perfil', texto: 'Mi perfil' },
]

/** Marco de las pantallas con sesión: encabezado con menú, usuario y botón de salir. */
export function LayoutPrivado() {
  const { usuario, tieneRol, cerrarSesion } = useAuth()
  const navegar = useNavigate()

  const salir = () => {
    cerrarSesion()
    navegar('/login', { replace: true })
  }

  return (
    <div className="flex min-h-svh flex-col bg-muted/40">
      <header className="border-b bg-background">
        <div className="mx-auto flex max-w-5xl flex-wrap items-center gap-x-6 gap-y-2 px-4 py-3">
          <div className="flex items-center gap-2 font-semibold">
            <Sprout className="size-5 text-green-700" aria-hidden="true" />
            SAA
          </div>

          <nav className="flex flex-wrap gap-1" aria-label="Menú principal">
            {MENU.filter((item) => !item.roles || tieneRol(...item.roles)).map((item) => (
              <NavLink
                key={item.ruta}
                to={item.ruta}
                end={item.ruta === '/'}
                className={({ isActive }) =>
                  cn(
                    'rounded-md px-2.5 py-1.5 text-sm transition-colors hover:bg-muted',
                    isActive ? 'bg-muted font-medium text-foreground' : 'text-muted-foreground',
                  )
                }
              >
                {item.texto}
              </NavLink>
            ))}
          </nav>

          <div className="ml-auto flex items-center gap-3">
            {usuario && (
              <div className="text-right text-sm leading-tight">
                <div className="font-medium">{usuario.nombreCompleto}</div>
                <div className="text-xs text-muted-foreground">{NOMBRE_VISIBLE_ROL[usuario.rol]}</div>
              </div>
            )}
            <Button variant="outline" size="sm" onClick={salir}>
              <LogOut aria-hidden="true" />
              Salir
            </Button>
          </div>
        </div>
      </header>

      <main className="mx-auto w-full max-w-5xl flex-1 px-4 py-8">
        <Outlet />
      </main>
    </div>
  )
}
