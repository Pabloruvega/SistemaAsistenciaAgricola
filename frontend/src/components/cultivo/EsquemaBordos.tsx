import { formatoNumero } from '@/lib/calculadoraInsumos'
import type { Marco } from '@/types/ciclo'

/**
 * Corte transversal de tres bordos, para ver el marco de plantación que se está simulando.
 * Es ilustrativo: respeta la cantidad de hileras y de cintas, no la escala exacta.
 */
export function EsquemaBordos({ marco }: { marco: Marco }) {
  const bordos = 3
  const anchoBordo = 120
  const ancho = anchoBordo * bordos + 40
  const alto = 130
  const piso = 92
  const hileras = Math.min(Math.max(Math.round(marco.hilerasPorBordo) || 1, 1), 8)
  const cintas = Math.min(Math.max(marco.lineasCintaPorBordo, 0), 2)

  const descripcion =
    `Corte de tres bordos de ${formatoNumero(marco.distanciaEntreSurcosCm, 2)} cm con ${hileras} ` +
    `${hileras === 1 ? 'hilera' : 'hileras'} de plantas` +
    (cintas > 0 ? ` y ${cintas} ${cintas === 1 ? 'línea' : 'líneas'} de cinta por bordo.` : ', riego por surco.')

  return (
    <figure className="grid gap-2">
      <svg viewBox={`0 0 ${ancho} ${alto}`} role="img" aria-label={descripcion} className="w-full text-foreground">
        {Array.from({ length: bordos }, (_, b) => {
          const x0 = 20 + b * anchoBordo
          const centro = x0 + anchoBordo / 2
          // Lomo del bordo con el surco a cada lado
          const lomo = `M${x0} ${piso} Q${x0 + 14} ${piso} ${x0 + 22} ${piso - 26} L${x0 + anchoBordo - 22} ${piso - 26} Q${x0 + anchoBordo - 14} ${piso} ${x0 + anchoBordo} ${piso} Z`
          const anchoUtil = anchoBordo - 56
          const xs = Array.from({ length: hileras }, (_, i) => x0 + 28 + (hileras === 1 ? anchoUtil / 2 : (anchoUtil * i) / (hileras - 1)))
          const xCintas =
            cintas === 1 ? [centro] : cintas === 2 ? [centro - anchoUtil / 4, centro + anchoUtil / 4] : []
          return (
            <g key={b}>
              <path d={lomo} className="fill-[#c9b59a] dark:fill-[#5a4a38]" />
              {xs.map((x) => (
                <g key={x}>
                  <line x1={x} y1={piso - 26} x2={x} y2={piso - 44} className="stroke-primary" strokeWidth={2} />
                  <circle cx={x} cy={piso - 48} r={6} className="fill-primary" />
                </g>
              ))}
              {xCintas.map((x) => (
                <circle key={x} cx={x} cy={piso - 22} r={3.5} className="fill-sky-600 dark:fill-sky-400" />
              ))}
              {/* Agua en el surco con riego por surco */}
              {cintas === 0 && (
                <path d={`M${x0 + anchoBordo - 8} ${piso - 2} h16`} className="stroke-sky-600 dark:stroke-sky-400" strokeWidth={4} strokeLinecap="round" />
              )}
            </g>
          )
        })}
        <line x1={20} y1={piso} x2={ancho - 20} y2={piso} className="stroke-muted-foreground" strokeWidth={1} />
        {/* Cota: distancia entre surcos (de centro a centro del surco) */}
        <g className="fill-muted-foreground stroke-muted-foreground" fontSize={12}>
          <line x1={20 + anchoBordo} y1={piso + 14} x2={20 + 2 * anchoBordo} y2={piso + 14} strokeWidth={1} />
          <line x1={20 + anchoBordo} y1={piso + 8} x2={20 + anchoBordo} y2={piso + 20} strokeWidth={1} />
          <line x1={20 + 2 * anchoBordo} y1={piso + 8} x2={20 + 2 * anchoBordo} y2={piso + 20} strokeWidth={1} />
          <text x={20 + 1.5 * anchoBordo} y={piso + 32} textAnchor="middle" stroke="none">
            {formatoNumero(marco.distanciaEntreSurcosCm, 2)} cm entre surcos
          </text>
        </g>
      </svg>
      <figcaption className="text-[13px] text-muted-foreground">
        Plantas cada {formatoNumero(marco.distanciaEntrePlantasCm, 2)} cm sobre la hilera
        {cintas > 0 ? '. Puntos celestes: cinta de goteo.' : '. Celeste: agua en el surco.'}
      </figcaption>
    </figure>
  )
}
