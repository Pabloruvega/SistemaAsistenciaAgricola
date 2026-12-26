import type { Punto } from '@/types/lote'

/**
 * Cálculos geométricos en el navegador, para responder AL INSTANTE mientras se dibuja (RNF03).
 * Son una vista previa: la superficie oficial la calcula PostGIS al guardar, y la validación
 * definitiva de líneas cruzadas la hace el dominio del backend.
 */

/** Radio de la Tierra en metros (el que usa Leaflet para medir). */
const RADIO_TIERRA = 6378137

const aRadianes = (grados: number) => (grados * Math.PI) / 180

/**
 * Superficie aproximada en hectáreas, sobre una esfera. Puede diferir levemente de la de PostGIS,
 * que mide sobre el elipsoide (WGS 84); por eso en pantalla se muestra como "aprox." hasta guardar.
 */
export function superficieHectareas(puntos: Punto[]): number {
  if (puntos.length < 3) return 0
  let suma = 0
  for (let i = 0; i < puntos.length; i++) {
    const a = puntos[i]
    const b = puntos[(i + 1) % puntos.length]
    suma += aRadianes(b.longitud - a.longitud) * (2 + Math.sin(aRadianes(a.latitud)) + Math.sin(aRadianes(b.latitud)))
  }
  return Math.abs((suma * RADIO_TIERRA * RADIO_TIERRA) / 2) / 10_000
}

/** HU-05: ¿hay lados que se cruzan o se tocan? Misma regla que Perimetro.cs del backend. */
export function tieneLadosCruzados(puntos: Punto[]): boolean {
  const n = puntos.length
  if (n < 4) return false
  for (let i = 0; i < n; i++) {
    const a1 = puntos[i]
    const a2 = puntos[(i + 1) % n]
    for (let j = i + 1; j < n; j++) {
      if (j === i + 1 || (i === 0 && j === n - 1)) continue // lados vecinos
      if (seIntersectan(a1, a2, puntos[j], puntos[(j + 1) % n])) return true
    }
  }
  return false
}

function orientacion(a: Punto, b: Punto, c: Punto) {
  return (b.longitud - a.longitud) * (c.latitud - a.latitud) - (b.latitud - a.latitud) * (c.longitud - a.longitud)
}

function enSegmento(a: Punto, b: Punto, p: Punto) {
  return (
    p.longitud >= Math.min(a.longitud, b.longitud) &&
    p.longitud <= Math.max(a.longitud, b.longitud) &&
    p.latitud >= Math.min(a.latitud, b.latitud) &&
    p.latitud <= Math.max(a.latitud, b.latitud)
  )
}

function seIntersectan(p1: Punto, p2: Punto, q1: Punto, q2: Punto) {
  const d1 = orientacion(q1, q2, p1)
  const d2 = orientacion(q1, q2, p2)
  const d3 = orientacion(p1, p2, q1)
  const d4 = orientacion(p1, p2, q2)
  if (((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0))) return true
  return (
    (d1 === 0 && enSegmento(q1, q2, p1)) ||
    (d2 === 0 && enSegmento(q1, q2, p2)) ||
    (d3 === 0 && enSegmento(p1, p2, q1)) ||
    (d4 === 0 && enSegmento(p1, p2, q2))
  )
}

/** Formato argentino: 12,3456 ha */
export const formatoHectareas = (ha: number, decimales = 2) =>
  `${ha.toLocaleString('es-AR', { minimumFractionDigits: decimales, maximumFractionDigits: decimales })} ha`

/**
 * Centro del polígono (centroide de área), para preguntarle a Georef dónde está el lote.
 * A diferencia del promedio de los vértices, no se corre hacia el lado que tiene más puntos.
 */
export function centroide(puntos: Punto[]): Punto | null {
  if (puntos.length < 3) return null
  let area = 0
  let lat = 0
  let lon = 0
  for (let i = 0; i < puntos.length; i++) {
    const a = puntos[i]
    const b = puntos[(i + 1) % puntos.length]
    const cruz = a.longitud * b.latitud - b.longitud * a.latitud
    area += cruz
    lon += (a.longitud + b.longitud) * cruz
    lat += (a.latitud + b.latitud) * cruz
  }
  if (Math.abs(area) < 1e-15) return null
  return { latitud: lat / (3 * area), longitud: lon / (3 * area) }
}
