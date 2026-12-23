import { useEffect, useId, useState } from 'react'
import { ShieldAlert } from 'lucide-react'
import { Aviso } from '@/components/Aviso'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { Label } from '@/components/ui/label'
import { interpretarError } from '@/lib/api'
import { listarAuditoria } from '@/services/auditoriaService'
import { NOMBRE_ACCION, NOMBRE_MOTIVO, type PaginaAuditoria, type RegistroAuditoria } from '@/types/auditoria'

const TAMANO_PAGINA = 20

const formatoFecha = new Intl.DateTimeFormat('es-AR', { dateStyle: 'short', timeStyle: 'medium' })

/** RNF13: bitácora de acciones críticas, solo para el Super Administrador. */
export function AuditoriaPage() {
  const idAccion = useId()
  const idSeguridad = useId()
  const [pagina, setPagina] = useState(1)
  const [accion, setAccion] = useState('')
  const [soloSeguridad, setSoloSeguridad] = useState(false)
  const [datos, setDatos] = useState<PaginaAuditoria | null>(null)
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState<string | null>(null)

  // Solo pide los datos; "cargando" lo activan los cambios de página o filtro (más abajo)
  useEffect(() => {
    let vigente = true
    listarAuditoria({ pagina, tamanoPagina: TAMANO_PAGINA, accion, soloSeguridad })
      .then((d) => {
        if (!vigente) return
        setDatos(d)
        setError(null)
      })
      .catch((err) => vigente && setError(interpretarError(err).mensaje))
      .finally(() => vigente && setCargando(false))
    return () => {
      vigente = false
    }
  }, [pagina, accion, soloSeguridad])

  const totalPaginas = datos ? Math.max(1, Math.ceil(datos.total / TAMANO_PAGINA)) : 1

  const irAPagina = (nueva: number) => {
    setCargando(true)
    setPagina(nueva)
  }
  // Cambiar un filtro vuelve a la primera página
  const cambiarAccion = (valor: string) => {
    setCargando(true)
    setAccion(valor)
    setPagina(1)
  }
  const cambiarSoloSeguridad = (valor: boolean) => {
    setCargando(true)
    setSoloSeguridad(valor)
    setPagina(1)
  }

  return (
    <div className="grid gap-6">
      <div>
        <h1 className="text-2xl font-semibold">Auditoría</h1>
        <p className="text-sm text-muted-foreground">Registro de las acciones críticas del sistema, del más reciente al más antiguo.</p>
      </div>

      <div className="flex flex-wrap items-end gap-4">
        <div className="grid gap-1.5">
          <Label htmlFor={idAccion}>Acción</Label>
          <select
            id={idAccion}
            value={accion}
            onChange={(e) => cambiarAccion(e.target.value)}
            className="h-8 rounded-lg border border-input bg-background px-2 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
          >
            <option value="">Todas</option>
            {Object.entries(NOMBRE_ACCION).map(([valor, texto]) => (
              <option key={valor} value={valor}>
                {texto}
              </option>
            ))}
          </select>
        </div>
        <label htmlFor={idSeguridad} className="flex h-8 items-center gap-2 text-sm">
          <input
            id={idSeguridad}
            type="checkbox"
            checked={soloSeguridad}
            onChange={(e) => cambiarSoloSeguridad(e.target.checked)}
            className="size-4 accent-primary"
          />
          Solo eventos de seguridad
        </label>
      </div>

      {error && <Aviso tipo="error">{error}</Aviso>}

      {datos && (
        <Card className="py-0">
          <CardContent className="overflow-x-auto px-0">
            <table className="w-full min-w-[720px] text-sm" aria-busy={cargando}>
              <thead className="border-b bg-muted/50 text-left text-xs text-muted-foreground">
                <tr>
                  <th className="px-4 py-2.5 font-medium">Fecha y hora</th>
                  <th className="px-4 py-2.5 font-medium">Acción</th>
                  <th className="px-4 py-2.5 font-medium">Usuario</th>
                  <th className="px-4 py-2.5 font-medium">Entidad</th>
                  <th className="px-4 py-2.5 font-medium">Detalle</th>
                </tr>
              </thead>
              <tbody className={cargando ? 'opacity-50' : undefined}>
                {datos.registros.length === 0 && (
                  <tr>
                    <td colSpan={5} className="px-4 py-8 text-center text-muted-foreground">
                      No hay registros con esos filtros.
                    </td>
                  </tr>
                )}
                {datos.registros.map((r) => (
                  <FilaRegistro key={r.id} registro={r} />
                ))}
              </tbody>
            </table>
          </CardContent>
        </Card>
      )}

      {datos && datos.total > 0 && (
        <div className="flex flex-wrap items-center justify-between gap-3 text-sm">
          <span className="text-muted-foreground">
            {datos.total} {datos.total === 1 ? 'registro' : 'registros'} · página {pagina} de {totalPaginas}
          </span>
          <div className="flex gap-2">
            <Button variant="outline" size="sm" disabled={pagina <= 1 || cargando} onClick={() => irAPagina(pagina - 1)}>
              Anterior
            </Button>
            <Button variant="outline" size="sm" disabled={pagina >= totalPaginas || cargando} onClick={() => irAPagina(pagina + 1)}>
              Siguiente
            </Button>
          </div>
        </div>
      )}
    </div>
  )
}

function FilaRegistro({ registro: r }: { registro: RegistroAuditoria }) {
  return (
    <tr className="border-b align-top last:border-0">
      <td className="whitespace-nowrap px-4 py-3 tabular-nums">{formatoFecha.format(new Date(r.momento))}</td>
      <td className="px-4 py-3">
        <span className="inline-flex items-center gap-1.5">
          {r.esEventoDeSeguridad && (
            <ShieldAlert className="size-4 shrink-0 text-amber-600" aria-label="Evento de seguridad" />
          )}
          {NOMBRE_ACCION[r.accion] ?? r.accion}
        </span>
      </td>
      <td className="px-4 py-3">
        {r.usuarioNombre ? (
          <>
            <div>{r.usuarioNombre}</div>
            <div className="text-xs text-muted-foreground">{r.usuarioEmail}</div>
          </>
        ) : (
          <span className="text-muted-foreground">—</span>
        )}
      </td>
      <td className="whitespace-nowrap px-4 py-3">
        {r.tipoEntidad}
        {r.entidadId !== null && <span className="text-muted-foreground"> #{r.entidadId}</span>}
      </td>
      <td className="px-4 py-3 text-muted-foreground">{describirDetalles(r.detalles)}</td>
    </tr>
  )
}

/** Nombres en pantalla de las claves de details. Una clave que no esté acá se muestra tal cual. */
const ETIQUETA_DETALLE: Record<string, string> = {
  correo: 'correo',
  rol: 'rol',
  correoAnterior: 'antes',
  correoNuevo: 'ahora',
  nombreAnterior: 'antes',
  nombreNuevo: 'ahora',
  reenvioActivacion: 'reenvío de activación',
  nombre: 'nombre',
  hectareas: 'ha',
  cambios: 'cambios',
  hectareasAnteriores: 'ha antes',
  hectareasNuevas: 'ha ahora',
}

/** Convierte el JSON de details en un texto corto y legible. */
function describirDetalles(detalles: Record<string, unknown>): string {
  const partes: string[] = []
  for (const [clave, valor] of Object.entries(detalles)) {
    if (valor === null || valor === undefined || valor === '') continue
    if (clave === 'motivo' && typeof valor === 'string') partes.push(NOMBRE_MOTIVO[valor] ?? valor)
    else {
      const etiqueta = ETIQUETA_DETALLE[clave] ?? clave
      partes.push(`${etiqueta}: ${typeof valor === 'boolean' ? (valor ? 'sí' : 'no') : String(valor)}`)
    }
  }
  return partes.length > 0 ? partes.join(' · ') : '—'
}
