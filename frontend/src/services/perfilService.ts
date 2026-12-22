import { api } from '@/lib/api'
import type { Usuario } from '@/types/usuario'

/** PerfilController (api/perfil): el usuario autenticado sobre su propio perfil (RF04). */

export const obtenerPerfil = () => api.get<Usuario>('/api/perfil').then((r) => r.data)

export const actualizarPerfil = (nombreCompleto: string) =>
  api.put<Usuario>('/api/perfil', { nombreCompleto }).then((r) => r.data)

export const cambiarContrasena = (contrasenaActual: string, nuevaContrasena: string) =>
  api.put('/api/perfil/contrasena', { contrasenaActual, nuevaContrasena })
