import { useEffect, useRef, useState } from 'react'
import { centroide } from '@/lib/geometria'
import { listarLocalidades, obtenerUbicacion, type EntidadGeoref, type UbicacionGeoref } from '@/services/georefService'
import type { Punto } from '@/types/lote'

export type EstadoGeoref = 'inactivo' | 'buscando' | 'ok' | 'error'

/**
 * Pide a Georef la ubicación del centro del lote cada vez que el perímetro cambia.
 *  - Espera 800 ms sin cambios antes de preguntar (mientras se arrastra un punto no dispara consultas).
 *  - Redondea el centro a 4 decimales (unos 10 m): mover un poco un vértice no vuelve a consultar.
 *  - Si llega una respuesta vieja (de un perímetro anterior), se descarta.
 */
export function useUbicacionDesdeGeoref(puntos: Punto[], activo: boolean, alObtener: (u: UbicacionGeoref) => void): EstadoGeoref {
  const [estado, setEstado] = useState<EstadoGeoref>('inactivo')
  const alObtenerRef = useRef(alObtener)
  useEffect(() => {
    alObtenerRef.current = alObtener
  })

  const centro = activo ? centroide(puntos) : null
  const clave = centro ? `${centro.latitud.toFixed(4)},${centro.longitud.toFixed(4)}` : null

  useEffect(() => {
    if (!clave) return
    const [lat, lon] = clave.split(',').map(Number)
    let vigente = true
    const espera = window.setTimeout(() => {
      setEstado('buscando')
      obtenerUbicacion(lat, lon)
        .then((u) => {
          if (!vigente) return
          alObtenerRef.current(u)
          setEstado('ok')
        })
        .catch(() => vigente && setEstado('error')) // C08: Georef no respondió → carga manual
    }, 800)
    return () => {
      vigente = false
      window.clearTimeout(espera)
    }
  }, [clave])

  return estado
}

/** Localidades del departamento (para elegir de una lista). null mientras carga, si falla o si no hay departamento. */
export function useLocalidades(departamentoId: string | null | undefined): EntidadGeoref[] | null {
  const [datos, setDatos] = useState<{ id: string; lista: EntidadGeoref[] } | null>(null)

  useEffect(() => {
    if (!departamentoId) return
    let vigente = true
    listarLocalidades(departamentoId)
      .then((lista) => vigente && setDatos({ id: departamentoId, lista }))
      .catch(() => vigente && setDatos({ id: departamentoId, lista: [] })) // sin lista: se escribe a mano
    return () => {
      vigente = false
    }
  }, [departamentoId])

  return departamentoId && datos?.id === departamentoId ? datos.lista : null
}
