import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { toast } from 'sonner'
import { Aviso } from '@/components/Aviso'
import { EncabezadoPagina } from '@/components/EncabezadoPagina'
import { EsquemaBordos } from '@/components/cultivo/EsquemaBordos'
import { FormularioCultivo } from '@/components/cultivo/FormularioCultivo'
import { ResultadoInsumos } from '@/components/cultivo/ResultadoInsumos'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { useSimulacion } from '@/hooks/useSimulacion'
import { interpretarError } from '@/lib/api'
import { normalizarCampos } from '@/lib/erroresCampo'
import { datosConfiguracion, escenarioRecomendado, type Escenario } from '@/lib/escenarioCultivo'
import { formatoHectareas } from '@/lib/geometria'
import { modificarConfiguracion, obtenerCicloActivo, planificarCiclo } from '@/services/ciclosService'
import { listarCultivos } from '@/services/cultivosService'
import { obtenerLote } from '@/services/lotesService'
import type { Ciclo } from '@/types/ciclo'
import type { TipoCultivo } from '@/types/cultivo'
import type { Lote } from '@/types/lote'

/** Escenario a partir del ciclo guardado (para editar sin perder lo que el usuario había dejado). */
function escenarioDelCiclo(c: Ciclo): Escenario {
  const k = c.configuracion
  return {
    tipoCultivoId: k.tipoCultivoId,
    variedadCultivoId: k.variedadCultivoId,
    modalidad: k.modalidad,
    mesEstimadoInicio: k.mesEstimadoInicio,
    riego: k.riego,
    distanciaEntreSurcosCm: String(k.distanciaEntreSurcosCm),
    distanciaEntrePlantasCm: String(k.distanciaEntrePlantasCm),
    hilerasPorBordo: String(k.hilerasPorBordo),
    lineasCintaPorBordo: String(k.riego === 'Goteo' ? k.lineasCintaPorBordo : 1),
  }
}

/**
 * Configuración del cultivo del ciclo (RF09, HU-09). Sin ciclo activo, lo planifica; con ciclo, lo modifica.
 * Los insumos se ven al instante mientras se escribe (RF10, RF11); se guarda recién al confirmar.
 */
export function CicloPage() {
  const { id } = useParams()
  const loteId = Number(id)
  const navegar = useNavigate()
  const [lote, setLote] = useState<Lote | null>(null)
  const [cultivos, setCultivos] = useState<TipoCultivo[] | null>(null)
  const [ciclo, setCiclo] = useState<Ciclo | null>(null)
  const [escenario, setEscenario] = useState<Escenario | null>(null)
  const [errorCarga, setErrorCarga] = useState<string | null>(null)
  const [errorGuardar, setErrorGuardar] = useState<string | null>(null)
  const [campos, setCampos] = useState<Record<string, string>>({})
  const [guardando, setGuardando] = useState(false)

  useEffect(() => {
    Promise.all([obtenerLote(loteId), listarCultivos(), obtenerCicloActivo(loteId)])
      .then(([l, lista, c]) => {
        setLote(l)
        setCultivos(lista)
        setCiclo(c)
        if (c) setEscenario(escenarioDelCiclo(c))
        else if (lista[0]) setEscenario(escenarioRecomendado(lista[0]))
      })
      .catch((err) => setErrorCarga(interpretarError(err).mensaje))
  }, [loteId])

  const cultivo = cultivos?.find((c) => c.id === escenario?.tipoCultivoId)
  const enCurso = ciclo?.estado === 'EnCurso'
  const sim = useSimulacion(escenario, cultivo, lote?.superficieHectareas ?? 0, !enCurso)

  const guardar = async (e: FormEvent) => {
    e.preventDefault()
    if (!escenario || sim.error) return
    setGuardando(true)
    setErrorGuardar(null)
    setCampos({})
    try {
      const datos = datosConfiguracion(escenario)
      await (ciclo ? modificarConfiguracion(loteId, datos) : planificarCiclo(loteId, datos))
      toast.success(ciclo ? 'Se guardó la configuración del cultivo.' : 'Se planificó el ciclo del lote.')
      navegar(`/lotes/${loteId}`)
    } catch (err) {
      const error = interpretarError(err)
      setErrorGuardar(error.mensaje)
      setCampos(normalizarCampos(error.campos))
      setGuardando(false)
    }
  }

  if (errorCarga)
    return (
      <div className="grid gap-4">
        <Aviso tipo="error">{errorCarga}</Aviso>
        <Link to={`/lotes/${loteId}`} className="text-sm underline-offset-4 hover:underline">
          ← Volver al lote
        </Link>
      </div>
    )
  if (!lote || !cultivos || !escenario) return <p className="text-sm text-muted-foreground">Cargando…</p>

  if (!lote.puedeEditar || (ciclo && !ciclo.puedeEditar))
    return (
      <div className="grid gap-4">
        <Aviso tipo="info">Tenés acceso de solo lectura a este lote: no podés configurar su ciclo.</Aviso>
        <Link to={`/lotes/${loteId}`} className="text-sm underline-offset-4 hover:underline">
          ← Volver al lote
        </Link>
      </div>
    )

  return (
    <form onSubmit={guardar} className="grid gap-6" noValidate>
      <EncabezadoPagina
        volver={{ a: `/lotes/${loteId}`, texto: `Volver a ${lote.nombre}` }}
        etiqueta={ciclo ? 'Ciclo productivo' : 'Nuevo ciclo productivo'}
        titulo={ciclo ? 'Configuración del cultivo' : 'Planificar el ciclo'}
        descripcion={`${lote.nombre} · ${formatoHectareas(lote.superficieHectareas, 4)}`}
        acciones={
          <Button type="submit" disabled={guardando || Boolean(sim.error)}>
            {guardando ? 'Guardando…' : ciclo ? 'Guardar cambios' : 'Planificar ciclo'}
          </Button>
        }
      />
      {errorGuardar && <Aviso tipo="error">{errorGuardar}</Aviso>}

      <div className="grid items-start gap-6 lg:grid-cols-[minmax(0,1.1fr)_minmax(0,1fr)]">
        <Card>
          <CardHeader>
            <CardTitle>Cultivo y marco de plantación</CardTitle>
          </CardHeader>
          <CardContent>
            <FormularioCultivo
              cultivos={cultivos}
              valor={escenario}
              onCambio={setEscenario}
              conMes
              cultivoBloqueado={enCurso}
              errores={campos}
              deshabilitado={guardando}
            />
          </CardContent>
        </Card>

        <div className="grid gap-6 lg:sticky lg:top-6">
          <Card>
            <CardHeader>
              <CardTitle>Insumos para el lote</CardTitle>
            </CardHeader>
            <CardContent>
              <ResultadoInsumos
                insumos={sim.insumos}
                superficieHa={lote.superficieHectareas}
                modalidad={escenario.modalidad}
                recomendacionCinta={sim.cinta}
                advertencias={sim.avisos}
                error={sim.error}
              />
            </CardContent>
          </Card>
          {sim.marco && !sim.error && (
            <Card>
              <CardContent>
                <EsquemaBordos marco={sim.marco} />
              </CardContent>
            </Card>
          )}
        </div>
      </div>
    </form>
  )
}
