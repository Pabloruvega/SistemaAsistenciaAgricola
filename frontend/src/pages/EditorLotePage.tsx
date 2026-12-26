import { useCallback, useEffect, useId, useState, type FormEvent } from 'react'
import { MapPin } from 'lucide-react'
import { Link, useNavigate, useParams } from 'react-router'
import { toast } from 'sonner'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { MapaEditorLote } from '@/components/mapa/MapaEditorLote'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { Label } from '@/components/ui/label'
import { useLocalidades, useUbicacionDesdeGeoref } from '@/hooks/useGeoref'
import { interpretarError, type ErrorApi } from '@/lib/api'
import { formatoHectareas, superficieHectareas, tieneLadosCruzados } from '@/lib/geometria'
import { crearLote, editarLote, obtenerLote } from '@/services/lotesService'
import type { UbicacionGeoref } from '@/services/georefService'
import { textoUbicacion, type Punto, type Ubicacion } from '@/types/lote'

/**
 * RF05 / HU-05 (crear) y RF06 / HU-06 (editar) en una sola pantalla.
 * La superficie se muestra en tiempo real mientras se dibuja (cálculo aproximado en el navegador);
 * al guardar, el servidor la calcula con PostGIS y esa es la oficial.
 * Cancelar descarta los cambios: el lote queda como estaba (HU-06).
 *
 * Georef: al cerrar o cambiar el perímetro, provincia, departamento y municipio se completan solos.
 * Si Georef no responde (C08), se avisa y se completan a mano.
 */
export function EditorLotePage() {
  const { id } = useParams()
  const esEdicion = id !== undefined
  const navegar = useNavigate()

  const [cargando, setCargando] = useState(esEdicion)
  const [errorCarga, setErrorCarga] = useState<string | null>(null)
  const [nombre, setNombre] = useState('')
  const [puntos, setPuntos] = useState<Punto[]>([])
  const [puntosOriginales, setPuntosOriginales] = useState<Punto[]>([])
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
        setPuntosOriginales(l.perimetro)
        setUbicacion(l.ubicacion)
      })
      .catch((err) => setErrorCarga(interpretarError(err).mensaje))
      .finally(() => setCargando(false))
  }, [esEdicion, id])

  const cruzado = tieneLadosCruzados(puntos)
  const hectareas = superficieHectareas(puntos)
  const faltanPuntos = puntos.length < 3

  // En la edición solo se consulta Georef si el perímetro cambió (o si el lote no tenía ubicación)
  const perimetroCambio = !esEdicion || JSON.stringify(puntos) !== JSON.stringify(puntosOriginales) || !ubicacion.provinciaNombre
  const alObtenerUbicacion = useCallback((u: UbicacionGeoref) => {
    setUbicacion((anterior) => ({
      provinciaCodigo: u.provincia?.id ?? null,
      provinciaNombre: u.provincia?.nombre ?? null,
      departamentoCodigo: u.departamento?.id ?? null,
      departamentoNombre: u.departamento?.nombre ?? null,
      municipioNombre: u.municipio?.nombre ?? null,
      // La localidad se conserva solo si el lote sigue en el mismo departamento
      localidadNombre: anterior.departamentoCodigo === u.departamento?.id ? anterior.localidadNombre : null,
    }))
  }, [])
  const estadoGeoref = useUbicacionDesdeGeoref(puntos, !faltanPuntos && !cruzado && perimetroCambio && !cargando, alObtenerUbicacion)
  const localidades = useLocalidades(ubicacion.departamentoCodigo)
  const idLocalidad = useId()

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

  // Si se escribe a mano un nombre, su código oficial deja de corresponder y se borra
  const cambiarUbicacion = (campo: keyof Ubicacion, valor: string) =>
    setUbicacion((u) => ({
      ...u,
      [campo]: valor,
      ...(campo === 'provinciaNombre' && { provinciaCodigo: null }),
      ...(campo === 'departamentoNombre' && { departamentoCodigo: null }),
    }))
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

              {!faltanPuntos && (
                <div className="flex items-start gap-1.5 text-sm" aria-live="polite">
                  <MapPin className="mt-0.5 size-4 shrink-0 text-muted-foreground" aria-hidden="true" />
                  <span className={textoUbicacion({ ubicacion }) ? '' : 'text-muted-foreground'}>
                    {estadoGeoref === 'buscando' ? 'Buscando ubicación…' : textoUbicacion({ ubicacion }) || 'Sin ubicación'}
                  </span>
                </div>
              )}
              {estadoGeoref === 'error' && (
                <Aviso tipo="info">
                  No se pudo obtener la ubicación desde Georef. Podés completarla a mano en «Ubicación».
                </Aviso>
              )}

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

          {/* Se completa sola desde Georef; queda editable para corregir o para cargar a mano si falla (C08) */}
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
                  {localidades && localidades.length > 0 ? (
                    <div className="grid gap-1.5">
                      <Label htmlFor={idLocalidad}>Localidad</Label>
                      <select
                        id={idLocalidad}
                        value={ubicacion.localidadNombre ?? ''}
                        onChange={(e) => cambiarUbicacion('localidadNombre', e.target.value)}
                        className="h-8 w-full rounded-lg border border-input bg-transparent px-2 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
                      >
                        <option value="">Sin especificar</option>
                        {/* Si la localidad guardada no está en la lista (se cargó a mano), igual se muestra */}
                        {ubicacion.localidadNombre && !localidades.some((l) => l.nombre === ubicacion.localidadNombre) && (
                          <option value={ubicacion.localidadNombre}>{ubicacion.localidadNombre}</option>
                        )}
                        {localidades.map((l) => (
                          <option key={l.id} value={l.nombre}>
                            {l.nombre}
                          </option>
                        ))}
                      </select>
                    </div>
                  ) : (
                    <CampoFormulario
                      etiqueta="Localidad"
                      value={ubicacion.localidadNombre ?? ''}
                      onChange={(e) => cambiarUbicacion('localidadNombre', e.target.value)}
                      maxLength={150}
                    />
                  )}
                </div>
              </details>
            </CardContent>
          </Card>
        </div>
      </div>
    </form>
  )
}
