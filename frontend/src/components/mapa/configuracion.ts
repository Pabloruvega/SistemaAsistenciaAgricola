import type { LatLngTuple } from 'leaflet'

/**
 * Vista inicial cuando todavía no hay lotes: el Gran San Juan.
 * SUPUESTO: el TFT se centra en San Juan (UNIDE); cambiarlo si el sistema se usa en otra zona.
 */
export const CENTRO_INICIAL: LatLngTuple = [-31.5375, -68.5364]
export const ZOOM_INICIAL = 11

/** Colores de los polígonos (también los usa la leyenda). */
export const COLOR_LOTE = '#16a34a' // verde
export const COLOR_LOTE_INVALIDO = '#dc2626' // rojo: líneas cruzadas

export type CapaBase = 'satelite' | 'calles'

/** Clave de Esri para la imagen satelital (variable de entorno, restringida a los dominios del SAA). */
export const CLAVE_ESRI = import.meta.env.VITE_ESRI_API_KEY as string | undefined

/** Si no hay clave configurada, solo se ofrece el mapa de calles. */
export const HAY_SATELITE = Boolean(CLAVE_ESRI)
