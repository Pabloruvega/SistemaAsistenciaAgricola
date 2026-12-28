import { api } from '@/lib/api'
import type { DatosProducto, Producto } from '@/types/producto'

/** ProductosController (api/productos). Lo modifica solo el Super Administrador. */

/** incluirInactivos solo tiene efecto para el Super Administrador. */
export const listarProductos = (incluirInactivos = false) =>
  api.get<Producto[]>('/api/productos', { params: { incluirInactivos } }).then((r) => r.data)

export const crearProducto = (datos: DatosProducto) => api.post<Producto>('/api/productos', datos).then((r) => r.data)

export const editarProducto = (id: number, datos: DatosProducto) =>
  api.put<Producto>(`/api/productos/${id}`, datos).then((r) => r.data)

export const cambiarEstadoProducto = (id: number, activo: boolean) =>
  api.put<Producto>(`/api/productos/${id}/estado`, { activo }).then((r) => r.data)
