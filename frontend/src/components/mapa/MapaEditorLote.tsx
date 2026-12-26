import { useEffect, useMemo, useRef, useState } from 'react'
import { MapContainer, Marker, Polygon, Polyline, useMap, useMapEvents } from 'react-leaflet'
import L, { type LatLngTuple } from 'leaflet'
import { Crosshair, Trash2, Undo2, X } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { CapaDeFondo } from '@/components/mapa/CapasBase'
import { SelectorCapa } from '@/components/mapa/SelectorCapa'
import { CENTRO_INICIAL, COLOR_LOTE, COLOR_LOTE_INVALIDO, HAY_SATELITE, ZOOM_INICIAL, type CapaBase } from '@/components/mapa/configuracion'
import type { Punto } from '@/types/lote'

/**
 * RF05 / HU-05: dibujo del perímetro sobre el mapa.
 *  - Clic en el mapa: agrega un punto al final.
 *  - Arrastrar un punto: lo mueve (la superficie se recalcula mientras se arrastra).
 *  - Clic en un punto: lo selecciona; "Eliminar punto" lo borra.
 *  - "Deshacer" quita el último punto; "Limpiar" empieza de nuevo.
 */
interface Props {
  puntos: Punto[]
  onCambiar: (puntos: Punto[]) => void
  invalido?: boolean
}

const aLatLng = (p: Punto): LatLngTuple => [p.latitud, p.longitud]

// Íconos propios (div): evitan el problema de las imágenes del ícono por defecto de Leaflet con Vite
const icono = (seleccionado: boolean, primero: boolean) =>
  L.divIcon({
    className: '',
    html: `<span style="display:block;width:16px;height:16px;border-radius:9999px;border:2px solid #fff;
      box-shadow:0 0 0 1px rgba(0,0,0,.35);background:${seleccionado ? '#f59e0b' : primero ? '#1d4ed8' : '#16a34a'}"></span>`,
    iconSize: [16, 16],
    iconAnchor: [8, 8],
  })

export function MapaEditorLote({ puntos, onCambiar, invalido = false }: Props) {
  const [capa, setCapa] = useState<CapaBase>(HAY_SATELITE ? 'satelite' : 'calles')
  const [seleccionado, setSeleccionado] = useState<number | null>(null)
  const [puntosIniciales] = useState(puntos) // para encuadrar el lote al abrir la edición

  const color = invalido ? COLOR_LOTE_INVALIDO : COLOR_LOTE
  const posiciones = useMemo(() => puntos.map(aLatLng), [puntos])

  const mover = (i: number, latlng: L.LatLng) =>
    onCambiar(puntos.map((p, j) => (j === i ? { latitud: latlng.lat, longitud: latlng.lng } : p)))

  const eliminarSeleccionado = () => {
    if (seleccionado === null) return
    onCambiar(puntos.filter((_, j) => j !== seleccionado))
    setSeleccionado(null)
  }

  return (
    <div className="grid gap-2">
      <div className="flex flex-wrap gap-2">
        <Button type="button" variant="outline" size="sm" onClick={() => onCambiar(puntos.slice(0, -1))} disabled={puntos.length === 0}>
          <Undo2 aria-hidden="true" /> Deshacer
        </Button>
        <Button type="button" variant="outline" size="sm" onClick={eliminarSeleccionado} disabled={seleccionado === null}>
          <X aria-hidden="true" /> Eliminar punto
        </Button>
        <Button
          type="button"
          variant="outline"
          size="sm"
          onClick={() => {
            onCambiar([])
            setSeleccionado(null)
          }}
          disabled={puntos.length === 0}
        >
          <Trash2 aria-hidden="true" /> Limpiar
        </Button>
      </div>

      <div className="relative h-[60vh] min-h-[360px] overflow-hidden rounded-[14px] border">
        <MapContainer center={CENTRO_INICIAL} zoom={ZOOM_INICIAL} maxZoom={19} className="h-full w-full" doubleClickZoom={false}>
          <CapaDeFondo capa={capa} />
          <Encuadrar puntos={puntosIniciales} />
          <AgregarAlHacerClic
            onClic={(latlng) => {
              onCambiar([...puntos, { latitud: latlng.lat, longitud: latlng.lng }])
              setSeleccionado(null)
            }}
          />

          {puntos.length >= 3 && <Polygon positions={posiciones} pathOptions={{ color, weight: 2, fillOpacity: 0.25 }} />}
          {puntos.length === 2 && <Polyline positions={posiciones} pathOptions={{ color, weight: 2, dashArray: '6 6' }} />}

          {puntos.map((p, i) => (
            <Marker
              key={i}
              position={aLatLng(p)}
              icon={icono(i === seleccionado, i === 0)}
              draggable
              keyboard={false}
              title={`Punto ${i + 1}`}
              eventHandlers={{
                click: () => setSeleccionado(i === seleccionado ? null : i),
                drag: (e) => mover(i, (e.target as L.Marker).getLatLng()),
              }}
            />
          ))}

          <BotonMiUbicacion />
        </MapContainer>
        <SelectorCapa capa={capa} onCambiar={setCapa} />
      </div>

      <p className="text-[13px] text-muted-foreground">
        Hacé clic en el mapa para marcar los vértices del lote, en orden. Arrastrá un punto para moverlo o tocalo para
        seleccionarlo y eliminarlo. El primer punto se ve en azul.
      </p>
    </div>
  )
}

function AgregarAlHacerClic({ onClic }: { onClic: (latlng: L.LatLng) => void }) {
  useMapEvents({ click: (e) => onClic(e.latlng) })
  return null
}

/** Al abrir la edición de un lote existente, centra el mapa en él. */
function Encuadrar({ puntos }: { puntos: Punto[] }) {
  const mapa = useMap()
  useEffect(() => {
    if (puntos.length >= 3) mapa.fitBounds(L.latLngBounds(puntos.map(aLatLng)), { padding: [30, 30] })
  }, [mapa, puntos])
  return null
}

/** En el campo: centra el mapa en la posición del dispositivo (pide permiso al navegador). */
function BotonMiUbicacion() {
  const mapa = useMap()
  const [buscando, setBuscando] = useState(false)
  const ref = useRef<HTMLDivElement>(null)

  // Leaflet escucha los clics en el mapa con eventos nativos: se cortan acá para que tocar el botón
  // no agregue un punto debajo (stopPropagation de React llega tarde para eso)
  useEffect(() => {
    if (ref.current) L.DomEvent.disableClickPropagation(ref.current)
  }, [])

  if (!('geolocation' in navigator)) return null

  const ubicar = () => {
    setBuscando(true)
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        mapa.setView([pos.coords.latitude, pos.coords.longitude], 17)
        setBuscando(false)
      },
      () => setBuscando(false),
      { enableHighAccuracy: true, timeout: 10_000 },
    )
  }

  return (
    <div className="leaflet-bottom leaflet-left">
      <div ref={ref} className="leaflet-control">
        <button
          type="button"
          onClick={ubicar}
          disabled={buscando}
          className="flex items-center gap-1.5 rounded-md border bg-background px-2.5 py-1.5 text-xs shadow-sm hover:bg-muted"
        >
          <Crosshair className="size-3.5" aria-hidden="true" />
          {buscando ? 'Buscando…' : 'Mi ubicación'}
        </button>
      </div>
    </div>
  )
}
