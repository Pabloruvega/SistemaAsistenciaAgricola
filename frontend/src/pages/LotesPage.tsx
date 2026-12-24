import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { MapPinned, Plus } from 'lucide-react'
import { useAuth } from '@/auth/contextoAuth'
import { Aviso } from '@/components/Aviso'
import { MapaLotes } from '@/components/mapa/MapaLotes'
import { buttonVariants } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { interpretarError } from '@/lib/api'
import { formatoHectareas } from '@/lib/geometria'
import { listarLotes } from '@/services/lotesService'
import { NOMBRE_NIVEL, textoUbicacion, type Lote } from '@/types/lote'
import { ROLES_CREAN_LOTES } from '@/types/usuario'

/** RF08 / HU-08: listado de lotes con su superficie, sobre el mapa y en una tabla. */
export function LotesPage() {
  const { tieneRol } = useAuth()
  const navegar = useNavigate()
  const [lotes, setLotes] = useState<Lote[] | null>(null)
  const [error, setError] = useState<string | null>(null)
  const puedeCrear = tieneRol(...ROLES_CREAN_LOTES)

  useEffect(() => {
    listarLotes()
      .then(setLotes)
      .catch((err) => setError(interpretarError(err).mensaje))
  }, [])

  const total = lotes?.reduce((suma, l) => suma + l.superficieHectareas, 0) ?? 0

  return (
    <div className="grid gap-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-semibold">Lotes</h1>
          {lotes && lotes.length > 0 && (
            <p className="text-sm text-muted-foreground">
              {lotes.length} {lotes.length === 1 ? 'lote' : 'lotes'} · {formatoHectareas(total)} en total
            </p>
          )}
        </div>
        {puedeCrear && (
          <Link to="/lotes/nuevo" className={buttonVariants()}>
            <Plus aria-hidden="true" /> Nuevo lote
          </Link>
        )}
      </div>

      {error && <Aviso tipo="error">{error}</Aviso>}
      {!lotes && !error && <p className="text-sm text-muted-foreground">Cargando lotes…</p>}

      {lotes && lotes.length === 0 && (
        <Card>
          <CardContent className="grid justify-items-center gap-3 py-10 text-center">
            <MapPinned className="size-10 text-muted-foreground" aria-hidden="true" />
            <p className="font-medium">Todavía no hay lotes.</p>
            {puedeCrear && (
              <>
                <p className="text-sm text-muted-foreground">Marcá el perímetro de tu primer lote sobre el mapa.</p>
                <Link to="/lotes/nuevo" className={buttonVariants()}>
                  Crear el primero
                </Link>
              </>
            )}
          </CardContent>
        </Card>
      )}

      {lotes && lotes.length > 0 && (
        <>
          <MapaLotes lotes={lotes} alElegir={(l) => navegar(`/lotes/${l.id}`)} />
          <Card className="py-0">
            <CardContent className="overflow-x-auto px-0">
              <table className="w-full min-w-[560px] text-sm">
                <thead className="border-b bg-muted/50 text-left text-xs text-muted-foreground">
                  <tr>
                    <th className="px-4 py-2.5 font-medium">Nombre</th>
                    <th className="px-4 py-2.5 text-right font-medium">Superficie</th>
                    <th className="px-4 py-2.5 font-medium">Ubicación</th>
                    <th className="px-4 py-2.5 font-medium">Acceso</th>
                  </tr>
                </thead>
                <tbody>
                  {lotes.map((l) => (
                    <tr key={l.id} className="border-b last:border-0 hover:bg-muted/40">
                      <td className="px-4 py-3 font-medium">
                        <Link to={`/lotes/${l.id}`} className="underline-offset-4 hover:underline">
                          {l.nombre}
                        </Link>
                      </td>
                      <td className="whitespace-nowrap px-4 py-3 text-right tabular-nums">{formatoHectareas(l.superficieHectareas)}</td>
                      <td className="px-4 py-3 text-muted-foreground">{textoUbicacion(l) || '—'}</td>
                      <td className="px-4 py-3 text-muted-foreground">{l.nivelAcceso ? NOMBRE_NIVEL[l.nivelAcceso] : 'Administración'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </CardContent>
          </Card>
        </>
      )}
    </div>
  )
}
