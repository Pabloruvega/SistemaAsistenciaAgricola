import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { toast } from 'sonner'
import { ContextoAuth, type ValorAuth } from '@/auth/contextoAuth'
import {
  actualizarUsuarioGuardado,
  alCerrarSesion,
  cerrarSesionGuardada,
  guardarSesion,
  leerSesion,
  type Sesion,
} from '@/lib/sesion'
import * as authService from '@/services/authService'
import type { Rol, Usuario } from '@/types/usuario'

/** Mantiene la sesión en memoria y la sincroniza con localStorage (ver lib/sesion.ts). */
export function AuthProvider({ children }: { children: ReactNode }) {
  const [sesion, setSesion] = useState<Sesion | null>(() => leerSesion())

  // Cierre de sesión desde fuera de React (interceptor de axios ante un 401) o desde otro componente.
  useEffect(
    () =>
      alCerrarSesion((motivo) => {
        setSesion(null)
        if (motivo === 'expirada') {
          toast.warning('Tu sesión expiró. Volvé a iniciar sesión.', { id: 'sesion-expirada' })
        }
      }),
    [],
  )

  // Cierra la sesión automáticamente cuando vence el token (8 horas), aunque la pantalla siga abierta.
  useEffect(() => {
    if (!sesion) return
    const restante = new Date(sesion.expiraEn).getTime() - Date.now()
    const temporizador = window.setTimeout(() => cerrarSesionGuardada('expirada'), Math.max(restante, 0))
    return () => window.clearTimeout(temporizador)
  }, [sesion])

  const iniciarSesion = useCallback(async (email: string, contrasena: string) => {
    const respuesta = await authService.iniciarSesion(email, contrasena)
    setSesion(guardarSesion(respuesta))
    return respuesta.usuario
  }, [])

  const cerrarSesion = useCallback(() => cerrarSesionGuardada('manual'), [])

  const actualizarUsuario = useCallback((usuario: Usuario) => {
    actualizarUsuarioGuardado(usuario)
    setSesion((actual) => (actual ? { ...actual, usuario } : actual))
  }, [])

  const valor = useMemo<ValorAuth>(
    () => ({
      usuario: sesion?.usuario ?? null,
      estaAutenticado: sesion !== null,
      iniciarSesion,
      cerrarSesion,
      actualizarUsuario,
      tieneRol: (...roles: Rol[]) => (sesion ? roles.includes(sesion.usuario.rol) : false),
    }),
    [sesion, iniciarSesion, cerrarSesion, actualizarUsuario],
  )

  return <ContextoAuth.Provider value={valor}>{children}</ContextoAuth.Provider>
}
