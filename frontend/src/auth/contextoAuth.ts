import { createContext, useContext } from 'react'
import type { Rol, Usuario } from '@/types/usuario'

export interface ValorAuth {
  usuario: Usuario | null
  estaAutenticado: boolean
  iniciarSesion: (email: string, contrasena: string) => Promise<Usuario>
  cerrarSesion: () => void
  /** Refleja en pantalla los cambios del perfil sin volver a iniciar sesión. */
  actualizarUsuario: (usuario: Usuario) => void
  tieneRol: (...roles: Rol[]) => boolean
}

export const ContextoAuth = createContext<ValorAuth | null>(null)

/** Acceso a la sesión desde cualquier componente que esté dentro del AuthProvider. */
export function useAuth(): ValorAuth {
  const valor = useContext(ContextoAuth)
  if (!valor) throw new Error('useAuth debe usarse dentro de <AuthProvider>.')
  return valor
}
