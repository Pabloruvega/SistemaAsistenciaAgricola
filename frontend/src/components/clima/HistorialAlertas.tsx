import { useEffect, useState } from 'react'
import { BellRing, MailCheck } from 'lucide-react'
import { Aviso } from '@/components/Aviso'
import { IconoEvento } from '@/components/clima/IconoEvento'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError } from '@/lib/api'
import { detalleRiesgo, fechaHora, fechaLarga } from '@/lib/formatoClima'
import { listarAlertas } from '@/services/climaService'
import type { AlertaClimatica } from '@/types/clima'

const VISIBLES = 5

/** RF13: alertas climáticas registradas para el lote, con su acción recomendada. */
export function HistorialAlertas({ loteId }: { loteId: number }) {
  const [alertas, setAlertas] = useState<AlertaClimatica[] | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [todas, setTodas] = useState(false)

  useEffect(() => {
    let vigente = true
    listarAlertas(loteId, 20)
      .then((a) => vigente && setAlertas(a))
      .catch((err) => vigente && setError(interpretarError(err).mensaje))
    return () => {
      vigente = false
    }
  }, [loteId])

  const mostradas = alertas && (todas ? alertas : alertas.slice(0, VISIBLES))

  return (
    <Card>
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <BellRing className="size-5 text-primary" aria-hidden="true" /> Alertas
        </CardTitle>
        <CardDescription>Las alertas que generó el monitoreo para este lote, la más reciente primero.</CardDescription>
      </CardHeader>
      <CardContent className="grid gap-3">
        {error && <Aviso tipo="error">{error}</Aviso>}
        {!error && !alertas && <p className="text-sm text-muted-foreground">Cargando alertas…</p>}
        {alertas?.length === 0 && (
          <p className="text-sm text-muted-foreground">
            Todavía no hubo alertas. El monitoreo revisa el pronóstico cada 30 minutos mientras el ciclo está en curso.
          </p>
        )}
        {mostradas && mostradas.length > 0 && (
          <ul className="grid gap-3">
            {mostradas.map((a) => (
              <li key={a.id} className="rounded-lg border px-3 py-2.5 text-sm">
                <p className="flex items-center gap-1.5 font-medium">
                  <IconoEvento evento={a.evento} className="size-4 text-advertencia-foreground" />
                  {a.titulo} · <span className="font-normal first-letter:uppercase">{fechaLarga(a.fechaEvento)}</span>
                </p>
                <p className="mt-1 text-muted-foreground first-letter:uppercase">
                  {detalleRiesgo(a.evento, a.valorPronosticado, a.umbral)}
                </p>
                <p className="mt-1">
                  <strong>Qué hacer:</strong> {a.accionRecomendada}
                </p>
                <p className="mt-1.5 flex flex-wrap items-center gap-x-3 gap-y-1 text-xs text-muted-foreground">
                  <span>Detectada el {fechaHora(a.detectadaEn)}</span>
                  {a.emailEnviadoEn && (
                    <span className="flex items-center gap-1">
                      <MailCheck className="size-3.5" aria-hidden="true" /> Aviso por email enviado
                    </span>
                  )}
                </p>
              </li>
            ))}
          </ul>
        )}
        {alertas && alertas.length > VISIBLES && (
          <Button variant="outline" className="justify-self-start" onClick={() => setTodas((t) => !t)}>
            {todas ? 'Ver menos' : `Ver las ${alertas.length} alertas`}
          </Button>
        )}
      </CardContent>
    </Card>
  )
}
