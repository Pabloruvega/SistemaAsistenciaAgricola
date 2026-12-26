import { useEffect, useState } from 'react'
import { MapContainer, Polygon, Tooltip, useMap } from 'react-leaflet'
import L, { type LatLngTuple } from 'leaflet'
import { CapaDeFondo } from '@/components/mapa/CapasBase'
import { SelectorCapa } from '@/components/mapa/SelectorCapa'
import { CENTRO_INICIAL, COLOR_LOTE, HAY_SATELITE, ZOOM_INICIAL, type CapaBase } from '@/components/mapa/configuracion'
import { formatoHectareas } from '@/lib/geometria'
import type { Lote } from '@/types/lote'

/** Mapa de solo lectura con uno o varios lotes (listado y detalle). */
export function MapaLotes({ lotes, alElegir, alto = 'h-[45vh] min-h-[300px]' }: { lotes: Lote[]; alElegir?: (l: Lote) => void; alto?: string }) {
  const [capa, setCapa] = useState<CapaBase>(HAY_SATELITE ? 'satelite' : 'calles')
  return (
    <div className={`relative overflow-hidden rounded-[14px] border ${alto}`}>
      <MapContainer center={CENTRO_INICIAL} zoom={ZOOM_INICIAL} maxZoom={19} className="h-full w-full">
        <CapaDeFondo capa={capa} />
        <EncuadrarLotes lotes={lotes} />
        {lotes.map((l) => (
          <Polygon
            key={l.id}
            positions={l.perimetro.map((p): LatLngTuple => [p.latitud, p.longitud])}
            pathOptions={{ color: COLOR_LOTE, weight: 2, fillOpacity: 0.25 }}
            eventHandlers={alElegir ? { click: () => alElegir(l) } : undefined}
          >
            <Tooltip sticky>
              {l.nombre} · {formatoHectareas(l.superficieHectareas)}
            </Tooltip>
          </Polygon>
        ))}
      </MapContainer>
      <SelectorCapa capa={capa} onCambiar={setCapa} />
    </div>
  )
}

function EncuadrarLotes({ lotes }: { lotes: Lote[] }) {
  const mapa = useMap()
  useEffect(() => {
    const puntos = lotes.flatMap((l) => l.perimetro.map((p): LatLngTuple => [p.latitud, p.longitud]))
    if (puntos.length > 0) mapa.fitBounds(L.latLngBounds(puntos), { padding: [30, 30], maxZoom: 17 })
  }, [mapa, lotes])
  return null
}
