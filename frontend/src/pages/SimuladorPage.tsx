import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { EncabezadoPagina } from '@/components/EncabezadoPagina'
import { EsquemaBordos } from '@/components/cultivo/EsquemaBordos'
import { FormularioCultivo } from '@/components/cultivo/FormularioCultivo'
import { ResultadoInsumos } from '@/components/cultivo/ResultadoInsumos'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Label } from '@/components/ui/label'
import { useSimulacion } from '@/hooks/useSimulacion'
import { interpretarError } from '@/lib/api'
import { aNumero, escenarioRecomendado, type Escenario } from '@/lib/escenarioCultivo'
import { formatoHectareas } from '@/lib/geometria'
import { CLASE_SELECT } from '@/lib/textos'
import { listarCultivos } from '@/services/cultivosService'
import { listarLotes } from '@/services/lotesService'
import type { TipoCultivo } from '@/types/cultivo'
import type { Lote } from '@/types/lote'

/**
 * Simulador de bordos (RF11): prueba marcos de plantación y ve los insumos al instante, sin guardar nada.
 * El cálculo corre en el navegador con las mismas fórmulas que el backend (RNF02).
 */
export function SimuladorPage() {
  const [cultivos, setCultivos] = useState<TipoCultivo[] | null>(null)
  const [lotes, setLotes] = useState<Lote[]>([])
  const [error, setError] = useState<string | null>(null)
  const [escenario, setEscenario] = useState<Escenario | null>(null)
  const [superficie, setSuperficie] = useState('1')
  const [loteId, setLoteId] = useState('')

  useEffect(() => {
    listarCultivos()
      .then((lista) => {
        setCultivos(lista)
        if (lista[0]) setEscenario(escenarioRecomendado(lista[0]))
      })
      .catch((err) => setError(interpretarError(err).mensaje))
    // Los lotes son opcionales: si fallan, se escribe la superficie a mano
    listarLotes().then(setLotes).catch(() => setLotes([]))
  }, [])

  const cultivo = cultivos?.find((c) => c.id === escenario?.tipoCultivoId)
  const superficieHa = aNumero(superficie)
  const sim = useSimulacion(escenario, cultivo, superficieHa, false)

  const elegirLote = (id: string) => {
    setLoteId(id)
    const lote = lotes.find((l) => String(l.id) === id)
    if (lote) setSuperficie(String(lote.superficieHectareas))
  }

  return (
    <div className="grid gap-6">
      <EncabezadoPagina
        etiqueta="Campo"
        titulo="Simulador de bordos"
        descripcion="Probá distintos marcos de plantación y mirá cuántas plantas, semilla y cinta necesitás. No se guarda nada."
      />
      {error && <Aviso tipo="error">{error}</Aviso>}
      {!cultivos && !error && <p className="text-sm text-muted-foreground">Cargando cultivos…</p>}

      {cultivos && escenario && (
        <div className="grid items-start gap-6 lg:grid-cols-[minmax(0,1.1fr)_minmax(0,1fr)]">
          <Card>
            <CardHeader>
              <CardTitle>Escenario</CardTitle>
            </CardHeader>
            <CardContent className="grid gap-6">
              <div className="grid items-start gap-4 sm:grid-cols-2">
                <CampoFormulario
                  etiqueta="Superficie (ha)"
                  inputMode="decimal"
                  value={superficie}
                  onChange={(e) => {
                    setSuperficie(e.target.value)
                    setLoteId('')
                  }}
                />
                {lotes.length > 0 && (
                  <div className="grid gap-2">
                    <Label htmlFor="lote-simulador">Usar la superficie de un lote</Label>
                    <select id="lote-simulador" className={CLASE_SELECT} value={loteId} onChange={(e) => elegirLote(e.target.value)}>
                      <option value="">Ninguno</option>
                      {lotes.map((l) => (
                        <option key={l.id} value={l.id}>
                          {l.nombre} ({formatoHectareas(l.superficieHectareas)})
                        </option>
                      ))}
                    </select>
                  </div>
                )}
              </div>
              <FormularioCultivo cultivos={cultivos} valor={escenario} onCambio={setEscenario} />
            </CardContent>
          </Card>

          <div className="grid gap-6 lg:sticky lg:top-6">
            <Card>
              <CardHeader>
                <CardTitle>Resultado</CardTitle>
              </CardHeader>
              <CardContent>
                <ResultadoInsumos
                  insumos={sim.insumos}
                  superficieHa={superficieHa}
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
            {loteId && (
              <p className="text-sm">
                <Link to={`/lotes/${loteId}/ciclo`} className="font-semibold text-primary underline-offset-4 hover:underline">
                  Planificar el ciclo de este lote →
                </Link>
              </p>
            )}
          </div>
        </div>
      )}
    </div>
  )
}
