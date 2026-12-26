import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { ChevronRight, Plus } from 'lucide-react'
import { useAuth } from '@/auth/contextoAuth'
import { Aviso } from '@/components/Aviso'
import { EncabezadoPagina } from '@/components/EncabezadoPagina'
import { EstadoSistema } from '@/components/EstadoSistema'
import { buttonVariants } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError } from '@/lib/api'
import { formatoHectareas } from '@/lib/geometria'
import { listarLotes } from '@/services/lotesService'
import { NOMBRE_NIVEL, textoUbicacion, type Lote } from '@/types/lote'
import { ROLES_CREAN_LOTES } from '@/types/usuario'

const formatoDia = new Intl.DateTimeFormat('es-AR', { weekday: 'long', day: 'numeric', month: 'long' })
/** Cuántos lotes se muestran en el resumen; el resto se ve en "Ver todos". */
const LOTES_EN_RESUMEN = 5

function saludo(hora: number) {
  if (hora < 12) return 'Buen día'
  if (hora < 20) return 'Buenas tardes'
  return 'Buenas noches'
}

/** Pantalla inicial después del login: resumen de los lotes y estado del sistema. */
export function InicioPage() {
  const { usuario, tieneRol } = useAuth()
  const primerNombre = usuario?.nombreCompleto.split(' ')[0] ?? ''
  // La fecha se toma una sola vez al abrir la pantalla (no en cada render)
  const [ahora] = useState(() => new Date())
  const puedeCrear = tieneRol(...ROLES_CREAN_LOTES)

  const [lotes, setLotes] = useState<Lote[] | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    listarLotes()
      .then(setLotes)
      .catch((err) => setError(interpretarError(err).mensaje))
  }, [])

  const total = lotes?.reduce((suma, l) => suma + l.superficieHectareas, 0) ?? 0

  return (
    <div className="grid gap-7">
      <EncabezadoPagina
        etiqueta={formatoDia.format(ahora)}
        titulo={`${saludo(ahora.getHours())}, ${primerNombre}.`}
        acciones={
          puedeCrear && (
            <Link to="/lotes/nuevo" className={buttonVariants()}>
              <Plus aria-hidden="true" /> Nuevo lote
            </Link>
          )
        }
      />

      {error && <Aviso tipo="error">{error}</Aviso>}

      <section aria-label="Resumen" className="grid grid-cols-2 gap-3 sm:gap-4 lg:grid-cols-3">
        <Card size="sm" className="sm:[--card-spacing:--spacing(5)]">
          <CardContent className="grid gap-1">
            <p className="text-[13px] text-muted-foreground">Lotes registrados</p>
            <p className="text-3xl font-semibold tracking-tight tabular-nums">{lotes ? lotes.length : '—'}</p>
          </CardContent>
        </Card>
        <Card size="sm" className="sm:[--card-spacing:--spacing(5)]">
          <CardContent className="grid gap-1">
            <p className="text-[13px] text-muted-foreground">Superficie total</p>
            <p className="text-3xl font-semibold tracking-tight tabular-nums">{lotes ? formatoHectareas(total, 1) : '—'}</p>
          </CardContent>
        </Card>
        <Card size="sm" className="col-span-2 border border-dashed border-foreground/25 bg-transparent ring-0 sm:[--card-spacing:--spacing(5)] lg:col-span-1">
          <CardContent className="grid gap-1">
            <p className="text-[13px] text-muted-foreground">Ciclos en curso</p>
            <p className="text-sm leading-relaxed text-foreground/80">Disponible cuando se agreguen los ciclos productivos.</p>
          </CardContent>
        </Card>
      </section>

      <div className="grid items-start gap-5 lg:grid-cols-[minmax(0,2fr)_minmax(0,1fr)]">
        <Card className="gap-0 py-0">
          <CardHeader className="flex items-center justify-between border-b py-4">
            <CardTitle>
              <h2>Tus lotes</h2>
            </CardTitle>
            {lotes && lotes.length > 0 && (
              <Link to="/lotes" className="text-sm font-semibold text-primary underline-offset-4 hover:underline">
                Ver todos
              </Link>
            )}
          </CardHeader>
          <CardContent className="px-0">
            {!lotes && !error && <p className="px-5 py-6 text-sm text-muted-foreground">Cargando lotes…</p>}
            {lotes && lotes.length === 0 && (
              <p className="px-5 py-6 text-sm text-muted-foreground">
                Todavía no hay lotes.{' '}
                {puedeCrear && (
                  <Link to="/lotes/nuevo" className="font-semibold text-primary underline-offset-4 hover:underline">
                    Marcá el primero en el mapa.
                  </Link>
                )}
              </p>
            )}
            {lotes && lotes.length > 0 && (
              <ul>
                {lotes.slice(0, LOTES_EN_RESUMEN).map((l) => (
                  <li key={l.id} className="border-b last:border-0">
                    <Link to={`/lotes/${l.id}`} className="flex min-h-16 items-center gap-3 px-5 py-3 transition-colors hover:bg-muted/60">
                      <span className="grid min-w-0 flex-1">
                        <span className="truncate text-[15px] font-semibold">{l.nombre}</span>
                        <span className="truncate text-[13px] text-muted-foreground">{textoUbicacion(l) || 'Sin ubicación'}</span>
                      </span>
                      <span className="text-[15px] font-semibold tabular-nums">{formatoHectareas(l.superficieHectareas)}</span>
                      {l.nivelAcceso && (
                        <span className="hidden rounded-full border px-2.5 py-0.5 text-xs font-semibold text-foreground/80 sm:inline">
                          {NOMBRE_NIVEL[l.nivelAcceso]}
                        </span>
                      )}
                      <ChevronRight className="size-4 text-muted-foreground" aria-hidden="true" />
                    </Link>
                  </li>
                ))}
              </ul>
            )}
          </CardContent>
        </Card>

        <div className="grid gap-5">
          <Card className="border border-dashed border-foreground/25 bg-transparent ring-0">
            <CardHeader>
              <p className="etiqueta-seccion">Clima · Próximamente</p>
              <CardTitle>
                <h2>Alertas meteorológicas</h2>
              </CardTitle>
              <CardDescription className="leading-relaxed">
                Acá vas a ver el pronóstico de tus lotes y los avisos de helada, viento o granizo.
              </CardDescription>
            </CardHeader>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>
                <h2>Estado del sistema</h2>
              </CardTitle>
              <CardDescription>Conexión con la API y la base de datos.</CardDescription>
            </CardHeader>
            <CardContent>
              <EstadoSistema />
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  )
}
