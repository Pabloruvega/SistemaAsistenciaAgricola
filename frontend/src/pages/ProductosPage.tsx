import { useCallback, useEffect, useId, useState, type FormEvent } from 'react'
import { PackagePlus, Pencil } from 'lucide-react'
import { toast } from 'sonner'
import { EncabezadoPagina } from '@/components/EncabezadoPagina'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Label } from '@/components/ui/label'
import { interpretarError, type ErrorApi } from '@/lib/api'
import { CLASE_SELECT } from '@/lib/textos'
import { cambiarEstadoProducto, crearProducto, editarProducto, listarProductos } from '@/services/productosService'
import {
  NOMBRE_TIPO_PRODUCTO,
  NOMBRE_UNIDAD,
  TIPOS_PRODUCTO,
  UNIDADES,
  type DatosProducto,
  type Producto,
  type TipoProducto,
  type UnidadMedida,
} from '@/types/producto'

const VACIO: DatosProducto = { nombreComercial: '', tipo: 'Fertilizante', unidadPorDefecto: 'KilosPorHectarea' }

/**
 * RF14 / HU-14: catálogo de agroquímicos y fertilizantes. Solo el Super Administrador entra acá:
 * alta, edición y desactivación (nunca se borra, para no romper las aplicaciones ya registradas).
 */
export function ProductosPage() {
  const [productos, setProductos] = useState<Producto[] | null>(null)
  const [errorCarga, setErrorCarga] = useState<string | null>(null)
  const [verInactivos, setVerInactivos] = useState(false)
  /** null: sin formulario; 'nuevo': alta; un producto: edición */
  const [editando, setEditando] = useState<Producto | 'nuevo' | null>(null)
  const [cambiandoId, setCambiandoId] = useState<number | null>(null)

  const cargar = useCallback(
    () =>
      listarProductos(true)
        .then((lista) => {
          setProductos(lista)
          setErrorCarga(null)
        })
        .catch((err) => setErrorCarga(interpretarError(err).mensaje)),
    [],
  )

  useEffect(() => {
    cargar()
  }, [cargar])

  const reemplazar = (p: Producto) =>
    setProductos((lista) => {
      if (!lista) return [p]
      const sinEl = lista.filter((x) => x.id !== p.id)
      return [...sinEl, p].sort((a, b) => a.nombreComercial.localeCompare(b.nombreComercial, 'es'))
    })

  const alternarEstado = async (p: Producto) => {
    setCambiandoId(p.id)
    try {
      const actualizado = await cambiarEstadoProducto(p.id, !p.activo)
      reemplazar(actualizado)
      toast.success(
        actualizado.activo
          ? `"${actualizado.nombreComercial}" vuelve a estar disponible.`
          : `"${actualizado.nombreComercial}" ya no se ofrece en las aplicaciones nuevas.`,
      )
    } catch (err) {
      toast.error(interpretarError(err).mensaje)
    } finally {
      setCambiandoId(null)
    }
  }

  const activos = productos?.filter((p) => p.activo).length ?? 0
  const visibles = productos?.filter((p) => verInactivos || p.activo) ?? []

  return (
    <div className="grid gap-6">
      <EncabezadoPagina
        etiqueta={productos ? `Administración · ${activos} ${activos === 1 ? 'producto activo' : 'productos activos'}` : 'Administración'}
        titulo="Catálogo de productos"
        descripcion="Agroquímicos y fertilizantes que los productores eligen al registrar una aplicación."
        acciones={
          editando === null && (
            <Button onClick={() => setEditando('nuevo')}>
              <PackagePlus aria-hidden="true" /> Nuevo producto
            </Button>
          )
        }
      />

      {editando !== null && (
        <FormularioProducto
          key={editando === 'nuevo' ? 'nuevo' : editando.id}
          producto={editando === 'nuevo' ? null : editando}
          alGuardar={(p, esNuevo) => {
            reemplazar(p)
            setEditando(null)
            toast.success(esNuevo ? `Se agregó "${p.nombreComercial}" al catálogo.` : 'Los cambios se guardaron.')
          }}
          alCancelar={() => setEditando(null)}
        />
      )}

      {errorCarga && (
        <Aviso tipo="error">
          {errorCarga}{' '}
          <button type="button" onClick={() => cargar()} className="font-medium underline">
            Reintentar
          </button>
        </Aviso>
      )}
      {!productos && !errorCarga && <p className="text-sm text-muted-foreground">Cargando catálogo…</p>}

      {productos && productos.length === 0 && (
        <Aviso tipo="info">El catálogo está vacío. Agregá el primer producto para que se pueda registrar aplicaciones.</Aviso>
      )}

      {productos && productos.length > 0 && (
        <>
          <label className="flex items-center gap-2 text-sm">
            <input
              type="checkbox"
              className="size-4 cursor-pointer accent-primary"
              checked={verInactivos}
              onChange={(e) => setVerInactivos(e.target.checked)}
            />
            Mostrar también los desactivados ({productos.length - activos})
          </label>
          <Card className="py-0">
            <CardContent className="overflow-x-auto px-0">
              <table className="w-full min-w-[640px] text-sm">
                <thead className="border-b bg-muted/50 text-left text-xs text-muted-foreground">
                  <tr>
                    <th className="px-4 py-2.5 font-medium">Nombre comercial</th>
                    <th className="px-4 py-2.5 font-medium">Tipo</th>
                    <th className="px-4 py-2.5 font-medium">Unidad por defecto</th>
                    <th className="px-4 py-2.5 font-medium">Estado</th>
                    <th className="px-4 py-2.5" aria-label="Acciones" />
                  </tr>
                </thead>
                <tbody>
                  {visibles.map((p) => (
                    <tr key={p.id} className={`border-b last:border-0 ${p.activo ? '' : 'text-muted-foreground'}`}>
                      <td className="px-4 py-2.5 font-medium">{p.nombreComercial}</td>
                      <td className="px-4 py-2.5">{NOMBRE_TIPO_PRODUCTO[p.tipo]}</td>
                      <td className="px-4 py-2.5">{NOMBRE_UNIDAD[p.unidadPorDefecto]}</td>
                      <td className="px-4 py-2.5">
                        <span
                          className={`rounded-full px-2 py-0.5 text-xs font-medium ${p.activo ? 'bg-exito text-exito-foreground' : 'bg-muted text-foreground/70'}`}
                        >
                          {p.activo ? 'Activo' : 'Desactivado'}
                        </span>
                      </td>
                      <td className="px-4 py-2 text-right whitespace-nowrap">
                        <Button variant="ghost" size="sm" onClick={() => setEditando(p)} aria-label={`Editar ${p.nombreComercial}`}>
                          <Pencil aria-hidden="true" /> Editar
                        </Button>
                        <Button
                          variant="ghost"
                          size="sm"
                          disabled={cambiandoId === p.id}
                          onClick={() => alternarEstado(p)}
                        >
                          {p.activo ? 'Desactivar' : 'Reactivar'}
                        </Button>
                      </td>
                    </tr>
                  ))}
                  {visibles.length === 0 && (
                    <tr>
                      <td colSpan={5} className="px-4 py-6 text-center text-muted-foreground">
                        Todos los productos están desactivados.
                      </td>
                    </tr>
                  )}
                </tbody>
              </table>
            </CardContent>
          </Card>
        </>
      )}
    </div>
  )
}

function FormularioProducto({
  producto,
  alGuardar,
  alCancelar,
}: {
  producto: Producto | null
  alGuardar: (p: Producto, esNuevo: boolean) => void
  alCancelar: () => void
}) {
  const [datos, setDatos] = useState<DatosProducto>(
    producto ? { nombreComercial: producto.nombreComercial, tipo: producto.tipo, unidadPorDefecto: producto.unidadPorDefecto } : VACIO,
  )
  const [guardando, setGuardando] = useState(false)
  const [error, setError] = useState<ErrorApi | null>(null)
  const idTipo = useId()
  const idUnidad = useId()

  const guardar = async (e: FormEvent) => {
    e.preventDefault()
    setError(null)
    if (!datos.nombreComercial.trim()) {
      setError({ estado: 400, mensaje: '', campos: { nombreComercial: 'El nombre comercial es obligatorio.' } })
      return
    }
    setGuardando(true)
    try {
      const enviado = { ...datos, nombreComercial: datos.nombreComercial.trim() }
      const p = producto ? await editarProducto(producto.id, enviado) : await crearProducto(enviado)
      alGuardar(p, producto === null)
    } catch (err) {
      setError(interpretarError(err))
      setGuardando(false)
    }
  }

  const errorGeneral = error && Object.keys(error.campos).length === 0 ? error.mensaje : null

  return (
    <Card>
      <CardHeader>
        <CardTitle>{producto ? `Editar "${producto.nombreComercial}"` : 'Nuevo producto'}</CardTitle>
        <CardDescription>La unidad por defecto se propone al registrar una aplicación; el productor la puede cambiar.</CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={guardar} className="grid gap-4 md:grid-cols-[2fr_1fr_1fr] md:items-start" noValidate>
          {errorGeneral && <Aviso tipo="error" className="md:col-span-3">{errorGeneral}</Aviso>}
          <CampoFormulario
            etiqueta="Nombre comercial"
            value={datos.nombreComercial}
            onChange={(e) => setDatos({ ...datos, nombreComercial: e.target.value })}
            error={error?.campos.nombreComercial}
            maxLength={150}
            autoFocus
            required
          />
          <div className="grid gap-2">
            <Label htmlFor={idTipo}>Tipo</Label>
            <select
              id={idTipo}
              className={CLASE_SELECT}
              value={datos.tipo}
              onChange={(e) => setDatos({ ...datos, tipo: e.target.value as TipoProducto })}
            >
              {TIPOS_PRODUCTO.map((t) => (
                <option key={t} value={t}>
                  {NOMBRE_TIPO_PRODUCTO[t]}
                </option>
              ))}
            </select>
          </div>
          <div className="grid gap-2">
            <Label htmlFor={idUnidad}>Unidad por defecto</Label>
            <select
              id={idUnidad}
              className={CLASE_SELECT}
              value={datos.unidadPorDefecto}
              onChange={(e) => setDatos({ ...datos, unidadPorDefecto: e.target.value as UnidadMedida })}
            >
              {UNIDADES.map((u) => (
                <option key={u} value={u}>
                  {NOMBRE_UNIDAD[u]}
                </option>
              ))}
            </select>
          </div>
          <div className="flex gap-2 md:col-span-3">
            <Button type="submit" disabled={guardando}>
              {guardando ? 'Guardando…' : producto ? 'Guardar cambios' : 'Agregar al catálogo'}
            </Button>
            <Button type="button" variant="outline" onClick={alCancelar} disabled={guardando}>
              Cancelar
            </Button>
          </div>
        </form>
      </CardContent>
    </Card>
  )
}
