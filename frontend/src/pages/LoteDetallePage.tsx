import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { Pencil, Trash2 } from 'lucide-react'
import { toast } from 'sonner'
import { EncabezadoPagina } from '@/components/EncabezadoPagina'
import { TarjetaCiclo } from '@/components/cultivo/TarjetaCiclo'
import { TarjetaAplicaciones } from '@/components/aplicaciones/TarjetaAplicaciones'
import { HistorialAlertas } from '@/components/clima/HistorialAlertas'
import { TarjetaClima } from '@/components/clima/TarjetaClima'
import { Aviso } from '@/components/Aviso'
import { DialogoConfirmacion } from '@/components/DialogoConfirmacion'
import { MapaLotes } from '@/components/mapa/MapaLotes'
import { Button, buttonVariants } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError } from '@/lib/api'
import { formatoHectareas } from '@/lib/geometria'
import { eliminarLote, obtenerLote } from '@/services/lotesService'
import { NOMBRE_NIVEL, textoUbicacion, type Lote } from '@/types/lote'

const formatoFecha = new Intl.DateTimeFormat('es-AR', { dateStyle: 'long' })

/** Detalle de un lote, con los botones de editar y eliminar según los permisos del usuario. */
export function LoteDetallePage() {
  const { id } = useParams()
  const navegar = useNavigate()
  const [lote, setLote] = useState<Lote | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [confirmando, setConfirmando] = useState(false)
  const [eliminando, setEliminando] = useState(false)

  useEffect(() => {
    obtenerLote(Number(id))
      .then(setLote)
      .catch((err) => setError(interpretarError(err).mensaje))
  }, [id])

  // RF07 / HU-07: borrado lógico, solo después de confirmar
  const eliminar = async () => {
    if (!lote) return
    setEliminando(true)
    try {
      await eliminarLote(lote.id)
      toast.success(`Se eliminó el lote "${lote.nombre}".`)
      navegar('/lotes', { replace: true })
    } catch (err) {
      toast.error(interpretarError(err).mensaje)
      setEliminando(false)
      setConfirmando(false)
    }
  }

  if (error)
    return (
      <div className="grid gap-4">
        <Aviso tipo="error">{error}</Aviso>
        <Link to="/lotes" className="text-sm underline-offset-4 hover:underline">
          ← Volver a lotes
        </Link>
      </div>
    )
  if (!lote) return <p className="text-sm text-muted-foreground">Cargando lote…</p>

  const ubicacion = textoUbicacion(lote)

  return (
    <div className="grid gap-6">
      <EncabezadoPagina
        volver={{ a: '/lotes', texto: 'Volver a lotes' }}
        titulo={lote.nombre}
        descripcion={[formatoHectareas(lote.superficieHectareas, 4), ubicacion].filter(Boolean).join(' · ')}
        acciones={
          (lote.puedeEditar || lote.puedeEliminar) && (
            <>
              {lote.puedeEditar && (
                <Link to={`/lotes/${lote.id}/editar`} className={buttonVariants({ variant: 'outline' })}>
                  <Pencil aria-hidden="true" /> Editar
                </Link>
              )}
              {lote.puedeEliminar && (
                <Button variant="destructive" onClick={() => setConfirmando(true)}>
                  <Trash2 aria-hidden="true" /> Eliminar
                </Button>
              )}
            </>
          )
        }
      />

      <MapaLotes lotes={[lote]} alto="h-[50vh] min-h-[320px]" />

      <div className="grid items-start gap-6 lg:grid-cols-2">
      <TarjetaCiclo loteId={lote.id} puedeEditarLote={lote.puedeEditar} />

      <Card>
        <CardHeader>
          <CardTitle>Datos del lote</CardTitle>
        </CardHeader>
        <CardContent>
          <dl className="grid grid-cols-[auto_1fr] gap-x-6 gap-y-2 text-sm">
            <dt className="text-muted-foreground">Superficie</dt>
            <dd className="tabular-nums">{formatoHectareas(lote.superficieHectareas, 4)}</dd>
            <dt className="text-muted-foreground">Puntos del perímetro</dt>
            <dd>{lote.perimetro.length}</dd>
            <dt className="text-muted-foreground">Ubicación</dt>
            <dd>{ubicacion || 'Sin datos'}</dd>
            <dt className="text-muted-foreground">Tu acceso</dt>
            <dd>{lote.nivelAcceso ? NOMBRE_NIVEL[lote.nivelAcceso] : 'Administración'}</dd>
            <dt className="text-muted-foreground">Creado</dt>
            <dd>{formatoFecha.format(new Date(lote.creadoEn))}</dd>
            <dt className="text-muted-foreground">Última modificación</dt>
            <dd>{formatoFecha.format(new Date(lote.actualizadoEn))}</dd>
          </dl>
        </CardContent>
      </Card>
      </div>

      <TarjetaAplicaciones loteId={lote.id} puedeEditar={lote.puedeEditar} />

      <div className="grid items-start gap-6 lg:grid-cols-2">
        <TarjetaClima loteId={lote.id} />
        <HistorialAlertas loteId={lote.id} />
      </div>

      <DialogoConfirmacion
        abierto={confirmando}
        titulo={`¿Eliminar el lote "${lote.nombre}"?`}
        textoConfirmar="Sí, eliminar"
        procesando={eliminando}
        onConfirmar={eliminar}
        onCancelar={() => setConfirmando(false)}
      >
        <p>El lote dejará de estar disponible y se detendrá su monitoreo climático.</p>
        <p>No se puede recuperar desde la aplicación. Sus ciclos e historial se conservan.</p>
      </DialogoConfirmacion>
    </div>
  )
}
