import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { CalendarCheck, Droplets, Settings2, Sprout } from 'lucide-react'
import { toast } from 'sonner'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { DialogoConfirmacion } from '@/components/DialogoConfirmacion'
import { Button, buttonVariants } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError } from '@/lib/api'
import { formatoNumero } from '@/lib/calculadoraInsumos'
import { obtenerCicloActivo, obtenerEstimacionCosecha, registrarSiembra } from '@/services/ciclosService'
import { NOMBRE_ESTADO, type Ciclo, type EstimacionCosecha } from '@/types/ciclo'
import { MESES, NOMBRE_MODALIDAD } from '@/types/cultivo'

const formatoFecha = new Intl.DateTimeFormat('es-AR', { dateStyle: 'long', timeZone: 'UTC' })
/** Las fechas del ciclo no tienen hora ("2026-10-15"): se muestran en UTC para que no corran un día. */
const fecha = (iso: string) => formatoFecha.format(new Date(`${iso}T00:00:00Z`))

/** Fecha de hoy en la zona del usuario, en formato "2026-12-26" (para el campo de fecha). */
function hoy() {
  const d = new Date()
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
}

function sumarDias(iso: string, dias: number) {
  const d = new Date(`${iso}T00:00:00Z`)
  d.setUTCDate(d.getUTCDate() + dias)
  return d.toISOString().slice(0, 10)
}

/** Ciclo productivo activo del lote, dentro del detalle del lote. */
export function TarjetaCiclo({ loteId, puedeEditarLote }: { loteId: number; puedeEditarLote: boolean }) {
  const [ciclo, setCiclo] = useState<Ciclo | null | undefined>(undefined)
  const [error, setError] = useState<string | null>(null)
  const [registrando, setRegistrando] = useState(false)
  const [fechaSiembra, setFechaSiembra] = useState(hoy)
  const [errorFecha, setErrorFecha] = useState<string | undefined>()
  const [enviando, setEnviando] = useState(false)

  useEffect(() => {
    obtenerCicloActivo(loteId)
      .then(setCiclo)
      .catch((err) => setError(interpretarError(err).mensaje))
  }, [loteId])

  const confirmarSiembra = async () => {
    if (!fechaSiembra) {
      setErrorFecha('Indicá la fecha.')
      return
    }
    setEnviando(true)
    setErrorFecha(undefined)
    try {
      setCiclo(await registrarSiembra(loteId, fechaSiembra))
      toast.success('Se registró la siembra. El ciclo está en curso.')
      setRegistrando(false)
    } catch (err) {
      const e = interpretarError(err)
      setErrorFecha(e.campos.fechaSiembra ?? e.mensaje)
    } finally {
      setEnviando(false)
    }
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle>Ciclo productivo</CardTitle>
      </CardHeader>
      <CardContent className="grid gap-4">
        {error && <Aviso tipo="error">{error}</Aviso>}
        {ciclo === undefined && !error && <p className="text-sm text-muted-foreground">Cargando ciclo…</p>}

        {ciclo === null && (
          <div className="grid gap-3">
            <p className="text-sm text-muted-foreground">Este lote no tiene un ciclo planificado ni en curso.</p>
            {puedeEditarLote && (
              <Link to={`/lotes/${loteId}/ciclo`} className={buttonVariants({ className: 'justify-self-start' })}>
                <Sprout aria-hidden="true" /> Planificar ciclo
              </Link>
            )}
          </div>
        )}

        {ciclo && <DetalleCiclo ciclo={ciclo} loteId={loteId} onRegistrar={() => setRegistrando(true)} />}
      </CardContent>

      {ciclo && (
        <DialogoConfirmacion
          abierto={registrando}
          titulo="Registrar siembra o trasplante"
          textoConfirmar="Registrar"
          procesando={enviando}
          onConfirmar={confirmarSiembra}
          onCancelar={() => setRegistrando(false)}
        >
          <p>El ciclo pasa a «en curso» y se estima la fecha de cosecha. Después ya no se puede cambiar el cultivo ni la variedad.</p>
          <CampoFormulario
            etiqueta={`Fecha de ${ciclo.configuracion.modalidad === 'Trasplante' ? 'trasplante' : 'siembra'}`}
            type="date"
            max={hoy()}
            value={fechaSiembra}
            onChange={(e) => setFechaSiembra(e.target.value)}
            error={errorFecha}
          />
        </DialogoConfirmacion>
      )}
    </Card>
  )
}

function DetalleCiclo({ ciclo, loteId, onRegistrar }: { ciclo: Ciclo; loteId: number; onRegistrar: () => void }) {
  const k = ciclo.configuracion
  const i = ciclo.insumos
  const [estimacion, setEstimacion] = useState<EstimacionCosecha | null>(null)

  // RF16: la fecha corregida por temperatura llega aparte (consulta el clima histórico); mientras tanto, la del ciclo
  useEffect(() => {
    if (!ciclo.fechaSiembra) return
    let vigente = true
    obtenerEstimacionCosecha(loteId)
      .then((e) => vigente && setEstimacion(e))
      .catch(() => {}) // si falla, queda la fecha del ciclo vegetativo
    return () => {
      vigente = false
    }
  }, [loteId, ciclo.fechaSiembra, ciclo.actualizadoEn])

  const fechaCosecha = estimacion?.fechaEstimada ?? ciclo.fechaEstimadaCosecha
  const variacion = estimacion?.variacionDias ?? ciclo.variacionCosechaDias ?? 0

  return (
    <div className="grid gap-4">
      <div className="flex flex-wrap items-center gap-2">
        <span className="rounded-full bg-accent px-2.5 py-0.5 text-xs font-semibold text-accent-foreground">
          {NOMBRE_ESTADO[ciclo.estado]}
        </span>
        <span className="font-serif text-lg">
          {k.cultivo}
          {k.variedad && <span className="text-muted-foreground"> · {k.variedad}</span>}
        </span>
      </div>

      <dl className="grid grid-cols-[auto_1fr] gap-x-6 gap-y-2 text-sm">
        <dt className="text-muted-foreground">Modalidad</dt>
        <dd>{NOMBRE_MODALIDAD[k.modalidad]}</dd>
        {ciclo.fechaSiembra ? (
          <>
            <dt className="text-muted-foreground">{k.modalidad === 'Trasplante' ? 'Trasplante' : 'Siembra'}</dt>
            <dd>{fecha(ciclo.fechaSiembra)}</dd>
          </>
        ) : (
          <>
            <dt className="text-muted-foreground">Inicio estimado</dt>
            <dd className="capitalize">{MESES[k.mesEstimadoInicio - 1]}</dd>
          </>
        )}
        {fechaCosecha && (
          <>
            <dt className="text-muted-foreground">Cosecha estimada</dt>
            <dd>
              {fecha(fechaCosecha)}
              {variacion > 0 && (
                <span className="block text-[13px] text-muted-foreground">
                  entre el {fecha(sumarDias(fechaCosecha, -variacion))} y el {fecha(sumarDias(fechaCosecha, variacion))}
                </span>
              )}
              {estimacion && estimacion.resultado !== 'SinSiembra' && (
                <span className="mt-1 block text-[13px] text-muted-foreground">{estimacion.mensaje}</span>
              )}
            </dd>
          </>
        )}
        <dt className="text-muted-foreground">Marco</dt>
        <dd>
          {formatoNumero(k.distanciaEntreSurcosCm, 2)} cm × {formatoNumero(k.distanciaEntrePlantasCm, 2)} cm, {k.hilerasPorBordo}{' '}
          {k.hilerasPorBordo === 1 ? 'hilera' : 'hileras'}
        </dd>
        <dt className="text-muted-foreground">Riego</dt>
        <dd>
          {k.riego === 'Goteo'
            ? `Goteo, ${k.lineasCintaPorBordo} ${k.lineasCintaPorBordo === 1 ? 'cinta' : 'cintas'} por bordo`
            : 'Surco'}
        </dd>
        <dt className="text-muted-foreground">{k.modalidad === 'Trasplante' ? 'Plantines' : 'Plantas'}</dt>
        <dd className="tabular-nums">{formatoNumero(i.plantasTotales)}</dd>
        {i.kgSemillaTotal !== null && (
          <>
            <dt className="text-muted-foreground">Semilla</dt>
            <dd className="tabular-nums">{formatoNumero(i.kgSemillaTotal, 2)} kg</dd>
          </>
        )}
        {i.metrosCintaTotal !== null && (
          <>
            <dt className="text-muted-foreground">Cinta</dt>
            <dd className="tabular-nums">{formatoNumero(i.metrosCintaTotal)} m</dd>
          </>
        )}
        {i.metrosSurcoTotal !== null && (
          <>
            <dt className="text-muted-foreground">Surcos</dt>
            <dd className="tabular-nums">{formatoNumero(i.metrosSurcoTotal)} m</dd>
          </>
        )}
        {ciclo.rendimientoProyectadoKg !== null && (
          <>
            <dt className="text-muted-foreground">Rendimiento estimado</dt>
            <dd className="tabular-nums">
              {formatoNumero(ciclo.rendimientoProyectadoKg / 1000, 1)} t
              <span className="text-muted-foreground"> · {formatoNumero(ciclo.rendimientoProyectadoKgHa / 1000, 1)} t/ha</span>
            </dd>
          </>
        )}
      </dl>

      {ciclo.recomendacionCinta && (
        <p className="flex items-center gap-2 text-sm">
          <Droplets className="size-4 text-primary" aria-hidden="true" />
          {ciclo.recomendacionCinta}
        </p>
      )}
      {ciclo.advertencias.map((a) => (
        <Aviso key={a} tipo="advertencia">
          {a}
        </Aviso>
      ))}
      <p className="text-[13px] text-muted-foreground">
        Las estimaciones son orientativas: el rendimiento parte del típico del cultivo ajustado por la densidad de plantas, y la
        fecha, del ciclo vegetativo corregido por la temperatura. No reemplazan el criterio técnico.
      </p>

      {ciclo.puedeEditar && (
        <div className="flex flex-wrap gap-2.5">
          <Link to={`/lotes/${loteId}/ciclo`} className={buttonVariants({ variant: 'outline' })}>
            <Settings2 aria-hidden="true" /> Modificar configuración
          </Link>
          {ciclo.estado === 'Planificado' && (
            <Button onClick={onRegistrar}>
              <CalendarCheck aria-hidden="true" /> Registrar siembra
            </Button>
          )}
        </div>
      )}
    </div>
  )
}
