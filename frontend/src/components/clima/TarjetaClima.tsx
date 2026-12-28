import { useEffect, useState } from 'react'
import { CloudSun, Droplets, Wind } from 'lucide-react'
import { Aviso } from '@/components/Aviso'
import { AtribucionClima } from '@/components/clima/AtribucionClima'
import { IconoEvento } from '@/components/clima/IconoEvento'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError } from '@/lib/api'
import { formatoNumero } from '@/lib/calculadoraInsumos'
import { detalleRiesgo, fechaCorta, fechaHora, fechaLarga, valorConUnidad } from '@/lib/formatoClima'
import { obtenerEstadoClima, obtenerPronostico } from '@/services/climaService'
import { NOMBRE_EVENTO, type EstadoServicioClima, type PronosticoLote } from '@/types/clima'

type Carga =
  | { tipo: 'cargando' }
  | { tipo: 'ok'; datos: PronosticoLote }
  | { tipo: 'sinServicio' } // 503: ningún proveedor respondió (RNF21)
  | { tipo: 'error'; mensaje: string }

/** RF12: pronóstico de los próximos días en el centro del lote, con los riesgos para su cultivo. */
export function TarjetaClima({ loteId }: { loteId: number }) {
  const [carga, setCarga] = useState<Carga>({ tipo: 'cargando' })
  const [estado, setEstado] = useState<EstadoServicioClima | null>(null)

  useEffect(() => {
    let vigente = true
    obtenerPronostico(loteId, 3)
      .then((datos) => vigente && setCarga({ tipo: 'ok', datos }))
      .catch((err) => {
        if (!vigente) return
        const e = interpretarError(err)
        setCarga(e.estado === 503 ? { tipo: 'sinServicio' } : { tipo: 'error', mensaje: e.mensaje })
      })
    // El estado del monitoreo es un dato extra: si falla, la tarjeta se muestra igual.
    obtenerEstadoClima()
      .then((e) => vigente && setEstado(e))
      .catch(() => {})
    return () => {
      vigente = false
    }
  }, [loteId])

  return (
    <Card>
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <CloudSun className="size-5 text-primary" aria-hidden="true" /> Clima
        </CardTitle>
        <CardDescription>Pronóstico de los próximos 3 días en el centro del lote.</CardDescription>
      </CardHeader>
      <CardContent className="grid gap-4">
        {estado && !estado.disponible && (
          <Aviso tipo="advertencia">
            El monitoreo climático está en pausa
            {estado.caidoDesde ? ` desde el ${fechaHora(estado.caidoDesde)}` : ''}: el servicio de pronóstico no responde.
            Mientras tanto no se generan alertas. El resto del sistema funciona con normalidad y se reintenta cada 5 minutos.
          </Aviso>
        )}

        {carga.tipo === 'cargando' && <p className="text-sm text-muted-foreground">Cargando pronóstico…</p>}
        {carga.tipo === 'error' && <Aviso tipo="error">{carga.mensaje}</Aviso>}
        {carga.tipo === 'sinServicio' && !(estado && !estado.disponible) && (
          <Aviso tipo="advertencia">
            El pronóstico no está disponible en este momento. Podés seguir usando el resto del sistema; probá de nuevo en unos
            minutos.
          </Aviso>
        )}
        {carga.tipo === 'ok' && <Pronostico datos={carga.datos} />}
      </CardContent>
    </Card>
  )
}

function Pronostico({ datos }: { datos: PronosticoLote }) {
  const riesgosDe = (fecha: string) => datos.riesgos.filter((r) => r.fecha === fecha)

  return (
    <>
      {datos.riesgos.length === 0 ? (
        <Aviso tipo="exito">No se anticipan riesgos climáticos para estos días.</Aviso>
      ) : (
        <Aviso tipo="advertencia">
          {datos.riesgos.length === 1 ? 'Se anticipa 1 riesgo' : `Se anticipan ${datos.riesgos.length} riesgos`}. Si el ciclo
          está en curso, las alertas llegan por email con la acción recomendada.
        </Aviso>
      )}

      <ul className="grid gap-2">
        {datos.dias.map((d) => {
          const riesgos = riesgosDe(d.fecha)
          return (
            <li
              key={d.fecha}
              className={`rounded-lg border px-3 py-2.5 text-sm ${riesgos.length ? 'border-advertencia-foreground/30 bg-advertencia/40' : ''}`}
            >
              <div className="flex flex-wrap items-center justify-between gap-x-4 gap-y-1">
                <span className="font-medium first-letter:uppercase" title={fechaLarga(d.fecha)}>
                  {fechaCorta(d.fecha)}
                </span>
                <span className="flex flex-wrap items-center gap-x-4 gap-y-1 tabular-nums text-muted-foreground">
                  <span>
                    <span className="sr-only">Mínima </span>
                    {formatoNumero(d.minimaC, 1)}°
                    <span aria-hidden="true"> / </span>
                    <span className="sr-only">, máxima </span>
                    <span className="font-medium text-foreground">{formatoNumero(d.maximaC, 1)}°</span>
                  </span>
                  {d.precipitacionMm !== null && (
                    <span className="flex items-center gap-1">
                      <Droplets className="size-3.5" aria-hidden="true" />
                      <span className="sr-only">Lluvia </span>
                      {valorConUnidad(d.precipitacionMm, 'mm')}
                    </span>
                  )}
                  {d.rafagaMaximaKmh !== null && (
                    <span className="flex items-center gap-1">
                      <Wind className="size-3.5" aria-hidden="true" />
                      <span className="sr-only">Ráfagas </span>
                      {valorConUnidad(d.rafagaMaximaKmh, 'km/h')}
                    </span>
                  )}
                </span>
              </div>
              {riesgos.length > 0 && (
                <ul className="mt-2 grid gap-1 text-advertencia-foreground">
                  {riesgos.map((r) => (
                    <li key={r.evento} className="flex items-start gap-1.5">
                      <IconoEvento evento={r.evento} className="mt-0.5 size-4 shrink-0" />
                      <span>
                        <strong>{NOMBRE_EVENTO[r.evento]}:</strong> {detalleRiesgo(r.evento, r.valorPronosticado, r.umbral)}
                      </span>
                    </li>
                  ))}
                </ul>
              )}
            </li>
          )
        })}
      </ul>

      <Umbrales datos={datos} />
      <AtribucionClima proveedor={datos.proveedor} />
    </>
  )
}

/** Qué valores disparan cada alerta, para que el productor entienda por qué aparece (o no) un riesgo. */
function Umbrales({ datos }: { datos: PronosticoLote }) {
  const partes: string[] = []
  if (datos.cultivo) {
    partes.push(
      datos.umbralHeladaC !== null ? `helada bajo ${valorConUnidad(datos.umbralHeladaC, '°C')}` : 'sin umbral de helada',
      datos.umbralCalorC !== null ? `calor sobre ${valorConUnidad(datos.umbralCalorC, '°C')}` : 'sin umbral de calor',
    )
  }
  partes.push(
    `lluvia desde ${valorConUnidad(datos.umbralLluviaMm, 'mm')} por día`,
    `ráfagas desde ${valorConUnidad(datos.umbralVientoKmh, 'km/h')}`,
  )
  return (
    <p className="text-xs text-muted-foreground">
      {datos.cultivo ? `Umbrales para ${datos.cultivo}: ` : 'Sin ciclo activo solo se evalúan lluvia y viento: '}
      {partes.join(' · ')}. Los de lluvia y viento son generales y provisorios.
    </p>
  )
}
