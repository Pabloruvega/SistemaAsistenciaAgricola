import { api } from '@/lib/api'

/** GeorefController (api/georef): pasa por el backend, que maneja el tiempo de espera y las fallas (C08). */

export interface EntidadGeoref {
  id: string
  nombre: string
}

export interface UbicacionGeoref {
  provincia: EntidadGeoref | null
  departamento: EntidadGeoref | null
  /** null si el punto queda fuera de un área municipal (frecuente en zonas rurales). */
  municipio: EntidadGeoref | null
}

export const obtenerUbicacion = (latitud: number, longitud: number) =>
  api.get<UbicacionGeoref>('/api/georef/ubicacion', { params: { lat: latitud, lon: longitud } }).then((r) => r.data)

export const listarLocalidades = (departamentoId: string) =>
  api.get<EntidadGeoref[]>('/api/georef/localidades', { params: { departamentoId } }).then((r) => r.data)
