import { api } from '@/lib/api'
import type { Rol, Usuario } from '@/types/usuario'

/** UsuariosController (api/usuarios): solo Administrador y Super Administrador. */

export interface DatosNuevoUsuario {
  nombreCompleto: string
  email: string
  contrasena: string
  rol: Rol
}

export const registrarUsuario = (datos: DatosNuevoUsuario) =>
  api.post<Usuario>('/api/usuarios', datos).then((r) => r.data)
