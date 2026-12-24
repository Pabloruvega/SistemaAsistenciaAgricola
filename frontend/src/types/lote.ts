/** Tipos de lotes. Reflejan LoteDto, PuntoDto y UbicacionDto del backend. */

export interface Punto {
  latitud: number
  longitud: number
}

export interface Ubicacion {
  provinciaCodigo?: string | null
  provinciaNombre?: string | null
  departamentoCodigo?: string | null
  departamentoNombre?: string | null
  municipioNombre?: string | null
  localidadNombre?: string | null
}

export type NivelAcceso = 'Propietario' | 'Asesor' | 'Lectura'

export interface Lote {
  id: number
  nombre: string
  perimetro: Punto[]
  superficieHectareas: number
  ubicacion: Ubicacion
  creadoEn: string
  actualizadoEn: string
  /** null cuando quien consulta no tiene acceso propio (Administrador o Super Administrador). */
  nivelAcceso: NivelAcceso | null
  puedeEditar: boolean
  puedeEliminar: boolean
}

export interface DatosLote {
  nombre: string
  perimetro: Punto[]
  ubicacion?: Ubicacion
}

export const NOMBRE_NIVEL: Record<NivelAcceso, string> = {
  Propietario: 'Propietario',
  Asesor: 'Asesor',
  Lectura: 'Solo lectura',
}

/** "Pocito, Pocito, San Juan": los datos administrativos que haya, de lo más chico a lo más grande. */
export function textoUbicacion(l: Pick<Lote, 'ubicacion'>) {
  const u = l.ubicacion
  return [u.localidadNombre, u.departamentoNombre, u.provinciaNombre].filter(Boolean).join(', ')
}
