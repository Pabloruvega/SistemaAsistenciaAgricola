import { useEffect, useMemo, useState, type FormEvent } from 'react'
import { toast } from 'sonner'
import { Aviso } from '@/components/Aviso'
import { IconoEvento } from '@/components/clima/IconoEvento'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError } from '@/lib/api'
import { actualizarMisPreferencias, obtenerMisPreferencias } from '@/services/climaService'
import type { PreferenciaAlerta } from '@/types/clima'

/** HU-13: qué tipos de alerta recibe el usuario y por qué canal. */
export function PreferenciasAlertas() {
  const [guardadas, setGuardadas] = useState<PreferenciaAlerta[] | null>(null)
  const [editadas, setEditadas] = useState<PreferenciaAlerta[]>([])
  const [error, setError] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  useEffect(() => {
    let vigente = true
    obtenerMisPreferencias()
      .then((p) => {
        if (!vigente) return
        setGuardadas(p)
        setEditadas(p)
      })
      .catch((err) => vigente && setError(interpretarError(err).mensaje))
    return () => {
      vigente = false
    }
  }, [])

  // Solo se mandan los tipos que cambiaron (el backend no toca los demás).
  const cambios = useMemo(
    () =>
      editadas.filter((e) => {
        const g = guardadas?.find((x) => x.evento === e.evento)
        return g && (g.email !== e.email || g.push !== e.push)
      }),
    [editadas, guardadas],
  )

  const cambiar = (evento: PreferenciaAlerta['evento'], canal: 'email' | 'push', valor: boolean) =>
    setEditadas((lista) => lista.map((p) => (p.evento === evento ? { ...p, [canal]: valor } : p)))

  const guardar = async (e: FormEvent) => {
    e.preventDefault()
    setGuardando(true)
    setError(null)
    try {
      const nuevas = await actualizarMisPreferencias(cambios.map(({ evento, email, push }) => ({ evento, email, push })))
      setGuardadas(nuevas)
      setEditadas(nuevas)
      toast.success('Tus preferencias de alertas se guardaron.')
    } catch (err) {
      setError(interpretarError(err).mensaje)
    } finally {
      setGuardando(false)
    }
  }

  const casilla = 'size-4 cursor-pointer accent-primary'

  return (
    <Card className="md:col-span-2">
      <CardHeader>
        <CardTitle>Alertas climáticas</CardTitle>
        <CardDescription>
          Elegí qué alertas querés recibir y por qué medio. Valen para todos los lotes a los que tenés acceso.
        </CardDescription>
      </CardHeader>
      <CardContent>
        {error && <Aviso tipo="error" className="mb-4">{error}</Aviso>}
        {!guardadas && !error && <p className="text-sm text-muted-foreground">Cargando preferencias…</p>}
        {guardadas && (
          <form onSubmit={guardar} className="grid gap-4">
            <table className="w-full max-w-lg text-sm">
              <thead>
                <tr className="border-b text-left text-muted-foreground">
                  <th scope="col" className="py-2 font-medium">Tipo de alerta</th>
                  <th scope="col" className="w-24 py-2 text-center font-medium">Email</th>
                  <th scope="col" className="w-24 py-2 text-center font-medium">En la app</th>
                </tr>
              </thead>
              <tbody>
                {editadas.map((p) => (
                  <tr key={p.evento} className="border-b last:border-0">
                    <th scope="row" className="py-2.5 text-left font-normal">
                      <span className="flex items-center gap-2">
                        <IconoEvento evento={p.evento} className="size-4 text-muted-foreground" />
                        {p.titulo}
                      </span>
                    </th>
                    <td className="text-center">
                      <input
                        type="checkbox"
                        className={casilla}
                        checked={p.email}
                        onChange={(e) => cambiar(p.evento, 'email', e.target.checked)}
                        aria-label={`${p.titulo} por email`}
                      />
                    </td>
                    <td className="text-center">
                      <input
                        type="checkbox"
                        className={casilla}
                        checked={p.push}
                        onChange={(e) => cambiar(p.evento, 'push', e.target.checked)}
                        aria-label={`${p.titulo} en la app`}
                      />
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
            <p className="text-xs text-muted-foreground">
              Por ahora las alertas llegan solo por email. Las notificaciones en la app se suman cuando el sistema se pueda
              instalar en el celular; tu elección ya queda guardada.
            </p>
            <Button type="submit" disabled={guardando || cambios.length === 0} className="justify-self-start">
              {guardando ? 'Guardando…' : 'Guardar preferencias'}
            </Button>
          </form>
        )}
      </CardContent>
    </Card>
  )
}
