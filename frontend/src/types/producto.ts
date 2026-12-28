/** Catálogo de productos (Fase 5, RF14). Refleja ProductoDto del backend. */

export type TipoProducto = 'Fertilizante' | 'Herbicida' | 'Fungicida' | 'Insecticida' | 'Otro'
export type UnidadMedida = 'LitrosPorHectarea' | 'KilosPorHectarea'

export const TIPOS_PRODUCTO: TipoProducto[] = ['Fertilizante', 'Herbicida', 'Fungicida', 'Insecticida', 'Otro']
export const UNIDADES: UnidadMedida[] = ['LitrosPorHectarea', 'KilosPorHectarea']

export const NOMBRE_TIPO_PRODUCTO: Record<TipoProducto, string> = {
  Fertilizante: 'Fertilizante',
  Herbicida: 'Herbicida',
  Fungicida: 'Fungicida',
  Insecticida: 'Insecticida',
  Otro: 'Otro',
}

/** Abreviatura que usa el TFT (RF15): "lts/ha", "kg/ha". */
export const NOMBRE_UNIDAD: Record<UnidadMedida, string> = {
  LitrosPorHectarea: 'lts/ha',
  KilosPorHectarea: 'kg/ha',
}

export interface Producto {
  id: number
  nombreComercial: string
  tipo: TipoProducto
  unidadPorDefecto: UnidadMedida
  activo: boolean
  creadoEn: string
}

export interface DatosProducto {
  nombreComercial: string
  tipo: TipoProducto
  unidadPorDefecto: UnidadMedida
}
