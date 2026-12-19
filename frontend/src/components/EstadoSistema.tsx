import { useEffect, useState } from 'react'
import { obtenerSalud, type HealthResponse } from '@/lib/api'

type Estado =
  | { tipo: 'cargando' }
  | { tipo: 'ok'; datos: HealthResponse }
  | { tipo: 'error'; mensaje: string }

/** Fase 0: muestra si el frontend llega a la API y si la API llega a la base de datos. */
export function EstadoSistema() {
  const [estado, setEstado] = useState<Estado>({ tipo: 'cargando' })

  useEffect(() => {
    obtenerSalud()
      .then((datos) => setEstado({ tipo: 'ok', datos }))
      .catch(() => setEstado({ tipo: 'error', mensaje: 'No se pudo conectar con la API' }))
  }, [])

  return (
    <ul className="space-y-3">
      <Fila
        etiqueta="API"
        ok={estado.tipo === 'ok'}
        cargando={estado.tipo === 'cargando'}
        detalle={estado.tipo === 'error' ? estado.mensaje : 'API OK'}
      />
      <Fila
        etiqueta="Base de datos (PostGIS)"
        ok={estado.tipo === 'ok' && estado.datos.baseDeDatos}
        cargando={estado.tipo === 'cargando'}
        detalle={estado.tipo === 'ok' && estado.datos.baseDeDatos ? 'Conectada' : 'Sin conexión'}
      />
    </ul>
  )
}

function Fila(props: { etiqueta: string; ok: boolean; cargando: boolean; detalle: string }) {
  const color = props.cargando ? 'bg-gray-300' : props.ok ? 'bg-green-600' : 'bg-red-600'
  return (
    <li className="flex items-center justify-between rounded-lg border border-gray-200 px-4 py-3">
      <span className="font-medium text-gray-800">{props.etiqueta}</span>
      <span className="flex items-center gap-2 text-sm text-gray-600">
        <span className={`h-2.5 w-2.5 rounded-full ${color}`} aria-hidden="true" />
        {props.cargando ? 'Verificando…' : props.detalle}
      </span>
    </li>
  )
}
