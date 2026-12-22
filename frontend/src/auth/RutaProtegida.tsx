import { Navigate, Outlet, useLocation } from 'react-router'
import { useAuth } from '@/auth/contextoAuth'
import type { Rol } from '@/types/usuario'

/**
 * RNF09: control de acceso en el frontend.
 *  - Sin sesión → al login, recordando a qué página quería ir.
 *  - Con sesión pero sin el rol necesario → pantalla "sin permiso".
 *
 * Esto solo ordena la navegación: la seguridad real la aplica el backend con [Authorize].
 */
export function RutaProtegida({ roles }: { roles?: Rol[] }) {
  const { estaAutenticado, tieneRol } = useAuth()
  const ubicacion = useLocation()

  if (!estaAutenticado) {
    return <Navigate to="/login" replace state={{ desde: ubicacion.pathname }} />
  }
  if (roles && !tieneRol(...roles)) {
    return <Navigate to="/sin-permiso" replace />
  }
  return <Outlet />
}

/** Para las pantallas públicas de acceso: si ya hay sesión, no tiene sentido mostrar el login. */
export function SoloSinSesion() {
  const { estaAutenticado } = useAuth()
  return estaAutenticado ? <Navigate to="/" replace /> : <Outlet />
}
