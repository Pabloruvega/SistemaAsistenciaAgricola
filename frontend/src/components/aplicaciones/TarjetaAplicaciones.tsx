import { useEffect, useId, useState, type FormEvent } from 'react'
import { FlaskConical, Plus } from 'lucide-react'
import { toast } from 'sonner'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Label } from '@/components/ui/label'
import { interpretarError, type ErrorApi } from '@/lib/api'
import { formatoNumero } from '@/lib/calculadoraInsumos'
import { fechaLarga } from '@/lib/formatoClima'
import { CLASE_SELECT } from '@/lib/textos'
import { listarAplicaciones, registrarAplicacion } from '@/services/aplicacionesService'
import { listarProductos } from '@/services/productosService'
import type { Aplicacion } from '@/types/aplicacion'
import { NOMBRE_TIPO_PRODUCTO, NOMBRE_UNIDAD, UNIDADES, type Producto, type UnidadMedida } from '@/types/producto'

const VISIBLES = 5

/** Fecha de hoy en la zona del usuario, "2026-12-28". */
function hoy() {
  const d = new Date()
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
}

/**
 * RF15 / HU-15: aplicaciones de fertilizantes y agroquímicos del ciclo activo.
 * No se muestra si el lote no tiene ciclo activo.
 */
export function TarjetaAplicaciones({ loteId, puedeEditar }: { loteId: number; puedeEditar: boolean }) {
  // undefined: cargando; null: sin ciclo activo
  const [aplicaciones, setAplicaciones] = useState<Aplicacion[] | null | undefined>(undefined)
  const [error, setError] = useState<string | null>(null)
  const [registrando, setRegistrando] = useState(false)
  const [todas, setTodas] = useState(false)

  useEffect(() => {
    let vigente = true
    listarAplicaciones(loteId)
      .then((a) => vigente && setAplicaciones(a))
      .catch((err) => vigente && setError(interpretarError(err).mensaje))
    return () => {
      vigente = false
    }
  }, [loteId])

  if (aplicaciones === null) return null // sin ciclo activo: no hay dónde registrar

  const mostradas = aplicaciones && (todas ? aplicaciones : aplicaciones.slice(0, VISIBLES))

  return (
    <Card>
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <FlaskConical className="size-5 text-primary" aria-hidden="true" /> Aplicaciones
        </CardTitle>
        <CardDescription>Fertilizantes y agroquímicos aplicados en el ciclo actual, el más reciente primero.</CardDescription>
      </CardHeader>
      <CardContent className="grid gap-4">
        {error && <Aviso tipo="error">{error}</Aviso>}
        {aplicaciones === undefined && !error && <p className="text-sm text-muted-foreground">Cargando aplicaciones…</p>}

        {puedeEditar && aplicaciones !== undefined && !registrando && (
          <Button variant="outline" className="justify-self-start" onClick={() => setRegistrando(true)}>
            <Plus aria-hidden="true" /> Registrar aplicación
          </Button>
        )}
        {registrando && (
          <FormularioAplicacion
            loteId={loteId}
            alGuardar={(a) => {
              setAplicaciones((lista) =>
                [a, ...(lista ?? [])].sort((x, y) => y.fechaAplicacion.localeCompare(x.fechaAplicacion) || y.id - x.id),
              )
              setRegistrando(false)
              toast.success('Se registró la aplicación.')
            }}
            alCancelar={() => setRegistrando(false)}
          />
        )}

        {aplicaciones?.length === 0 && !registrando && (
          <p className="text-sm text-muted-foreground">Todavía no hay aplicaciones registradas en este ciclo.</p>
        )}

        {mostradas && mostradas.length > 0 && (
          <ul className="grid gap-3">
            {mostradas.map((a) => (
              <li key={a.id} className="rounded-lg border px-3 py-2.5 text-sm">
                <div className="flex flex-wrap items-baseline justify-between gap-x-4 gap-y-1">
                  <p className="font-medium">
                    {a.producto} <span className="font-normal text-muted-foreground">· {NOMBRE_TIPO_PRODUCTO[a.tipoProducto]}</span>
                  </p>
                  <p className="tabular-nums">
                    {formatoNumero(a.dosis, 4)} {NOMBRE_UNIDAD[a.unidad]}
                  </p>
                </div>
                <p className="mt-0.5 text-muted-foreground first-letter:uppercase">{fechaLarga(a.fechaAplicacion)}</p>
                {a.observaciones && <p className="mt-1 whitespace-pre-line">{a.observaciones}</p>}
                <p className="mt-1.5 text-xs text-muted-foreground">Registrada por {a.registradaPor}</p>
              </li>
            ))}
          </ul>
        )}
        {aplicaciones && aplicaciones.length > VISIBLES && (
          <Button variant="outline" className="justify-self-start" onClick={() => setTodas((t) => !t)}>
            {todas ? 'Ver menos' : `Ver las ${aplicaciones.length} aplicaciones`}
          </Button>
        )}
      </CardContent>
    </Card>
  )
}

/** "1,5" o "1.5" → 1.5; null si no es un número con hasta 4 decimales. */
function leerDosis(texto: string): number | null {
  const limpio = texto.trim().replace(',', '.')
  if (!/^\d+(\.\d{1,4})?$/.test(limpio)) return null
  return Number(limpio)
}

function FormularioAplicacion({
  loteId,
  alGuardar,
  alCancelar,
}: {
  loteId: number
  alGuardar: (a: Aplicacion) => void
  alCancelar: () => void
}) {
  const [productos, setProductos] = useState<Producto[] | null>(null)
  const [productoId, setProductoId] = useState('')
  const [dosis, setDosis] = useState('')
  const [unidad, setUnidad] = useState<UnidadMedida>('KilosPorHectarea')
  const [fecha, setFecha] = useState(hoy)
  const [observaciones, setObservaciones] = useState('')
  const [errores, setErrores] = useState<Record<string, string>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)
  const idProducto = useId()
  const idUnidad = useId()
  const idObs = useId()

  useEffect(() => {
    listarProductos()
      .then(setProductos)
      .catch((err) => setErrorGeneral(interpretarError(err).mensaje))
  }, [])

  const elegirProducto = (id: string) => {
    setProductoId(id)
    const p = productos?.find((x) => String(x.id) === id)
    if (p) setUnidad(p.unidadPorDefecto) // la unidad del catálogo se propone; se puede cambiar
  }

  const guardar = async (e: FormEvent) => {
    e.preventDefault()
    setErrorGeneral(null)
    const valorDosis = leerDosis(dosis)
    const nuevos: Record<string, string> = {}
    if (!productoId) nuevos.productoId = 'Elegí un producto del catálogo.'
    if (!dosis.trim()) nuevos.dosis = 'La dosis es obligatoria.'
    else if (valorDosis === null || valorDosis <= 0) nuevos.dosis = 'Ingresá un número mayor que cero, con hasta 4 decimales.'
    if (!fecha) nuevos.fechaAplicacion = 'La fecha de aplicación es obligatoria.'
    else if (fecha > hoy()) nuevos.fechaAplicacion = 'La fecha no puede ser posterior a hoy.'
    setErrores(nuevos)
    if (Object.keys(nuevos).length > 0) return

    setGuardando(true)
    try {
      const a = await registrarAplicacion(loteId, {
        productoId: Number(productoId),
        dosis: valorDosis!,
        unidad,
        fechaAplicacion: fecha,
        observaciones: observaciones.trim() || null,
      })
      alGuardar(a)
    } catch (err) {
      const e: ErrorApi = interpretarError(err)
      if (Object.keys(e.campos).length > 0) setErrores(e.campos)
      else setErrorGeneral(e.mensaje)
      setGuardando(false)
    }
  }

  if (productos?.length === 0)
    return (
      <Aviso tipo="info">
        El catálogo de productos está vacío. El Super Administrador tiene que cargar los productos antes de registrar
        aplicaciones.{' '}
        <button type="button" className="font-medium underline" onClick={alCancelar}>
          Cerrar
        </button>
      </Aviso>
    )

  return (
    <form onSubmit={guardar} className="grid gap-4 rounded-lg border bg-muted/30 p-4" noValidate>
      {errorGeneral && <Aviso tipo="error">{errorGeneral}</Aviso>}
      <div className="grid gap-2">
        <Label htmlFor={idProducto}>Producto</Label>
        <select
          id={idProducto}
          className={CLASE_SELECT}
          value={productoId}
          onChange={(e) => elegirProducto(e.target.value)}
          disabled={!productos}
          aria-invalid={errores.productoId ? true : undefined}
          aria-describedby={errores.productoId ? `${idProducto}-error` : undefined}
        >
          <option value="">{productos ? 'Elegí un producto' : 'Cargando catálogo…'}</option>
          {productos?.map((p) => (
            <option key={p.id} value={p.id}>
              {p.nombreComercial} ({NOMBRE_TIPO_PRODUCTO[p.tipo].toLowerCase()})
            </option>
          ))}
        </select>
        {errores.productoId && (
          <p id={`${idProducto}-error`} className="text-[13px] text-destructive">
            {errores.productoId}
          </p>
        )}
      </div>
      <div className="grid gap-4 sm:grid-cols-2">
        <CampoFormulario
          etiqueta="Dosis aplicada"
          inputMode="decimal"
          value={dosis}
          onChange={(e) => setDosis(e.target.value)}
          error={errores.dosis}
          placeholder="Ej.: 150 o 2,5"
          required
        />
        <div className="grid gap-2">
          <Label htmlFor={idUnidad}>Unidad</Label>
          <select id={idUnidad} className={CLASE_SELECT} value={unidad} onChange={(e) => setUnidad(e.target.value as UnidadMedida)}>
            {UNIDADES.map((u) => (
              <option key={u} value={u}>
                {NOMBRE_UNIDAD[u]}
              </option>
            ))}
          </select>
        </div>
      </div>
      <CampoFormulario
        etiqueta="Fecha de aplicación"
        type="date"
        value={fecha}
        max={hoy()}
        onChange={(e) => setFecha(e.target.value)}
        error={errores.fechaAplicacion}
        required
      />
      <div className="grid gap-2">
        <Label htmlFor={idObs}>Observaciones (opcional)</Label>
        <textarea
          id={idObs}
          rows={3}
          maxLength={1000}
          value={observaciones}
          onChange={(e) => setObservaciones(e.target.value)}
          className="w-full rounded-lg border border-input bg-card px-3 py-2 text-base outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 md:text-[15px]"
          placeholder="Ej.: aplicación con mochila, viento calmo"
        />
        {errores.observaciones && <p className="text-[13px] text-destructive">{errores.observaciones}</p>}
      </div>
      <div className="flex gap-2">
        <Button type="submit" disabled={guardando || !productos}>
          {guardando ? 'Guardando…' : 'Registrar'}
        </Button>
        <Button type="button" variant="outline" onClick={alCancelar} disabled={guardando}>
          Cancelar
        </Button>
      </div>
    </form>
  )
}
