import { useEffect } from 'react'
import { TileLayer, useMap } from 'react-leaflet'
import { tiledMapLayer } from 'esri-leaflet'
import { CLAVE_ESRI, type CapaBase } from '@/components/mapa/configuracion'

/**
 * Mapas de fondo:
 *  - Satélite: Esri World Imagery (necesita VITE_ESRI_API_KEY, restringida a los dominios del SAA).
 *  - Calles: OpenStreetMap (no necesita clave).
 *
 * Atribución obligatoria: esri-leaflet agrega sola la de Esri y sus proveedores (la lee del servicio);
 * la de OpenStreetMap va en el TileLayer.
 */

const URL_IMAGEN_ESRI = 'https://ibasemaps-api.arcgis.com/arcgis/rest/services/World_Imagery/MapServer'

export function CapaDeFondo({ capa }: { capa: CapaBase }) {
  return capa === 'satelite' && CLAVE_ESRI ? <CapaSatelitalEsri clave={CLAVE_ESRI} /> : <CapaCalles />
}

function CapaCalles() {
  return (
    <TileLayer
      url="https://tile.openstreetmap.org/{z}/{x}/{y}.png"
      attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
      maxZoom={19}
    />
  )
}

/** esri-leaflet no trae componente de React: se agrega la capa al mapa a mano y se quita al desmontar. */
function CapaSatelitalEsri({ clave }: { clave: string }) {
  const mapa = useMap()
  useEffect(() => {
    const capa = tiledMapLayer({ url: URL_IMAGEN_ESRI, token: clave, maxZoom: 19 })
    capa.addTo(mapa)
    return () => {
      capa.remove()
    }
  }, [mapa, clave])
  return null
}
