import { api } from '@/lib/api'
import type { Rol, Usuario } from '@/types/usuario'

/** UsuariosController (api/usuarios): solo Administrador y Super Administrador. */

export interface DatosNuevoUsuario {
  nombreCompleto: string
  email: string
  contrasena: string
  rol: Rol
}

export const listarUsuarios = () => api.get<Usuario[]>('/api/usuarios').then((r) => r.data)

export const registrarUsuario = (datos: DatosNuevoUsuario) =>
  api.post<Usuario>('/api/usuarios', datos).then((r) => r.data)

/** RF04: el correo de un usuario solo lo cambia el Administrador. */
export const cambiarEmailUsuario = (id: number, nuevoEmail: string) =>
  api.put<Usuario>(`/api/usuarios/${id}/email`, { nuevoEmail }).then((r) => r.data)
