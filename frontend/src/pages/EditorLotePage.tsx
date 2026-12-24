import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { toast } from 'sonner'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { MapaEditorLote } from '@/components/mapa/MapaEditorLote'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { interpretarError, type ErrorApi } from '@/lib/api'
import { formatoHectareas, superficieHectareas, tieneLadosCruzados } from '@/lib/geometria'
import { crearLote, editarLote, obtenerLote } from '@/services/lotesService'
import type { Punto, Ubicacion } from '@/types/lote'

/**
 * RF05 / HU-05 (crear) y RF06 / HU-06 (editar) en una sola pantalla.
 * La superficie se muestra en tiempo real mientras se dibuja (cálculo aproximado en el navegador);
 * al guardar, el servidor la calcula con PostGIS y esa es la oficial.
 * Cancelar descarta los cambios: el lote queda como estaba (HU-06).
 */
export function EditorLotePage() {
  const { id } = useParams()
  const esEdicion = id !== undefined
  const navegar = useNavigate()

  const [cargando, setCargando] = useState(esEdicion)
  const [errorCarga, setErrorCarga] = useState<string | null>(null)
  const [nombre, setNombre] = useState('')
  const [puntos, setPuntos] = useState<Punto[]>([])
  const [ubicacion, setUbicacion] = useState<Ubicacion>({})
  const [guardando, setGuardando] = useState(false)
  const [error, setError] = useState<ErrorApi | null>(null)

  useEffect(() => {
    if (!esEdicion) return
    obtenerLote(Number(id))
      .then((l) => {
        if (!l.puedeEditar) {
          setErrorCarga('Tenés acceso de solo lectura a este lote.')
          return
        }
        setNombre(l.nombre)
        setPuntos(l.perimetro)
        setUbicacion(l.ubicacion)
      })
      .catch((err) => setErrorCarga(interpretarError(err).mensaje))
      .finally(() => setCargando(false))
  }, [esEdicion, id])

  const cruzado = tieneLadosCruzados(puntos)
  const hectareas = superficieHectareas(puntos)
  const faltanPuntos = puntos.length < 3

  const guardar = async (e: FormEvent) => {
    e.preventDefault()
    setGuardando(true)
    setError(null)
    const datos = { nombre: nombre.trim(), perimetro: puntos, ubicacion }
    try {
      const lote = esEdicion ? await editarLote(Number(id), datos) : await crearLote(datos)
      toast.success(`Lote guardado: ${formatoHectareas(lote.superficieHectareas, 4)}.`)
      navegar(`/lotes/${lote.id}`, { replace: true })
    } catch (err) {
      setError(interpretarError(err))
      setGuardando(false)
    }
  }

  const cambiarUbicacion = (campo: keyof Ubicacion, valor: string) => setUbicacion((u) => ({ ...u, [campo]: valor }))
  const volver = esEdicion ? `/lotes/${id}` : '/lotes'

  if (cargando) return <p className="text-sm text-muted-foreground">Cargando lote…</p>
  if (errorCarga)
    return (
      <div className="grid gap-4">
        <Aviso tipo="error">{errorCarga}</Aviso>
        <Link to="/lotes" className="text-sm underline-offset-4 hover:underline">
          ← Volver a lotes
        </Link>
      </div>
    )

  return (
    <form onSubmit={guardar} className="grid gap-6" noValidate>
      <div>
        <Link to={volver} className="text-sm text-muted-foreground underline-offset-4 hover:underline">
          ← Cancelar
        </Link>
        <h1 className="text-2xl font-semibold">{esEdicion ? 'Editar lote' : 'Nuevo lote'}</h1>
      </div>

      {error && !error.campos.nombre && <Aviso tipo="error">{error.mensaje}</Aviso>}

      <div className="grid gap-6 lg:grid-cols-[1fr_20rem] lg:items-start">
        <MapaEditorLote puntos={puntos} onCambiar={setPuntos} invalido={cruzado} />

        <div className="grid gap-4 lg:sticky lg:top-4">
          <Card>
            <CardContent className="grid gap-4">
              <CampoFormulario
                etiqueta="Nombre del lote"
                value={nombre}
                onChange={(e) => setNombre(e.target.value)}
                error={error?.campos.nombre}
                maxLength={150}
                required
              />

              <div aria-live="polite">
                <div className="text-xs text-muted-foreground">Superficie {faltanPuntos ? '' : '(aprox.)'}</div>
                <div className="text-2xl font-semibold tabular-nums">{faltanPuntos ? '—' : formatoHectareas(hectareas, 4)}</div>
                <div className="text-xs text-muted-foreground">
                  {puntos.length} {puntos.length === 1 ? 'punto' : 'puntos'}
                </div>
              </div>

              {faltanPuntos && <Aviso tipo="info">Marcá al menos 3 puntos en el mapa para cerrar el perímetro.</Aviso>}
              {cruzado && (
                <Aviso tipo="advertencia">
                  El perímetro tiene líneas cruzadas. Mové o eliminá puntos hasta que el contorno no se cruce consigo mismo.
                </Aviso>
              )}

              <div className="flex gap-2">
                <Button type="submit" disabled={guardando || faltanPuntos || cruzado || !nombre.trim()}>
                  {guardando ? 'Guardando…' : 'Guardar lote'}
                </Button>
                <Button type="button" variant="ghost" onClick={() => navegar(volver)} disabled={guardando}>
                  Cancelar
                </Button>
              </div>
            </CardContent>
          </Card>

          {/* C08: carga manual. En el próximo paso se completan solos desde Georef. */}
          <Card>
            <CardContent>
              <details>
                <summary className="cursor-pointer text-sm font-medium">Ubicación (opcional)</summary>
                <div className="mt-4 grid gap-3">
                  <CampoFormulario
                    etiqueta="Provincia"
                    value={ubicacion.provinciaNombre ?? ''}
                    onChange={(e) => cambiarUbicacion('provinciaNombre', e.target.value)}
                    maxLength={100}
                  />
                  <CampoFormulario
                    etiqueta="Departamento"
                    value={ubicacion.departamentoNombre ?? ''}
                    onChange={(e) => cambiarUbicacion('departamentoNombre', e.target.value)}
                    maxLength={150}
                  />
                  <CampoFormulario
                    etiqueta="Municipio"
                    value={ubicacion.municipioNombre ?? ''}
                    onChange={(e) => cambiarUbicacion('municipioNombre', e.target.value)}
                    maxLength={150}
                  />
                  <CampoFormulario
                    etiqueta="Localidad"
                    value={ubicacion.localidadNombre ?? ''}
                    onChange={(e) => cambiarUbicacion('localidadNombre', e.target.value)}
                    maxLength={150}
                  />
                </div>
              </details>
            </CardContent>
          </Card>
        </div>
      </div>
    </form>
  )
}
