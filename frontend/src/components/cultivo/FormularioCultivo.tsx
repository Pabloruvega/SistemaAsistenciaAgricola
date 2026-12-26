import { useId } from 'react'
import { RotateCcw } from 'lucide-react'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button } from '@/components/ui/button'
import { Label } from '@/components/ui/label'
import { escenarioRecomendado, lineasPara, type Escenario } from '@/lib/escenarioCultivo'
import { formatoNumero } from '@/lib/calculadoraInsumos'
import { CLASE_SELECT } from '@/lib/textos'
import { MESES, NOMBRE_MODALIDAD, type ModalidadSiembra, type TipoCultivo, type TipoRiego } from '@/types/cultivo'

interface Props {
  cultivos: TipoCultivo[]
  valor: Escenario
  onCambio: (e: Escenario) => void
  /** El simulador no pide mes de inicio; la configuración del ciclo sí. */
  conMes?: boolean
  /** Con el ciclo en curso no se puede cambiar el cultivo ni la variedad. */
  cultivoBloqueado?: boolean
  /** Errores por campo devueltos por el backend (claves como "marco.distanciaEntreSurcosCm"). */
  errores?: Record<string, string>
  deshabilitado?: boolean
}

function Selector({
  etiqueta,
  valor,
  onCambio,
  children,
  disabled,
  ayuda,
}: {
  etiqueta: string
  valor: string
  onCambio: (v: string) => void
  children: React.ReactNode
  disabled?: boolean
  ayuda?: string
}) {
  const id = useId()
  return (
    <div className="grid gap-2">
      <Label htmlFor={id}>{etiqueta}</Label>
      <select
        id={id}
        className={CLASE_SELECT}
        value={valor}
        disabled={disabled}
        onChange={(e) => onCambio(e.target.value)}
        aria-describedby={ayuda ? `${id}-ayuda` : undefined}
      >
        {children}
      </select>
      {ayuda && (
        <p id={`${id}-ayuda`} className="text-[13px] text-muted-foreground">
          {ayuda}
        </p>
      )}
    </div>
  )
}

/**
 * Cultivo, variedad, modalidad, riego y marco de plantación (RF09, RF11).
 * Al elegir un cultivo se precargan sus valores recomendados (HU-09); después se pueden cambiar.
 */
export function FormularioCultivo({ cultivos, valor, onCambio, conMes, cultivoBloqueado, errores = {}, deshabilitado }: Props) {
  const cultivo = cultivos.find((c) => c.id === valor.tipoCultivoId)
  const variedad = cultivo?.variedades.find((v) => v.id === valor.variedadCultivoId)
  const cambiar = (parcial: Partial<Escenario>) => onCambio({ ...valor, ...parcial })

  const elegirCultivo = (id: number) => {
    const nuevo = cultivos.find((c) => c.id === id)
    if (!nuevo) return
    // Cada cultivo tiene su temporada: se precargan también la modalidad y el primer mes recomendado
    onCambio(escenarioRecomendado(nuevo))
  }

  const elegirRiego = (riego: TipoRiego) => {
    if (!cultivo) return
    cambiar({ riego, lineasCintaPorBordo: String(lineasPara(cultivo, riego)) })
  }

  const restablecer = () => {
    if (!cultivo) return
    const r = escenarioRecomendado(cultivo)
    onCambio({ ...r, variedadCultivoId: valor.variedadCultivoId, modalidad: valor.modalidad, mesEstimadoInicio: valor.mesEstimadoInicio })
  }

  const recomendado = cultivo
    ? `${formatoNumero(cultivo.distanciaEntreSurcosCm, 2)} cm entre surcos, ${formatoNumero(cultivo.distanciaEntrePlantasCm, 2)} cm entre plantas, ` +
      `${cultivo.hilerasPorBordo} ${cultivo.hilerasPorBordo === 1 ? 'hilera' : 'hileras'} por bordo, riego por ${cultivo.riegoRecomendado === 'Goteo' ? 'goteo' : 'surco'}`
    : ''

  return (
    <fieldset disabled={deshabilitado} className="grid gap-5">
      <div className="grid items-start gap-4 sm:grid-cols-2">
        <Selector
          etiqueta="Cultivo"
          valor={String(valor.tipoCultivoId)}
          onCambio={(v) => elegirCultivo(Number(v))}
          disabled={cultivoBloqueado}
          ayuda={cultivoBloqueado ? 'El ciclo ya está en curso: no se puede cambiar el cultivo.' : (cultivo?.nombreCientifico ?? undefined)}
        >
          {cultivos.map((c) => (
            <option key={c.id} value={c.id}>
              {c.nombre}
            </option>
          ))}
        </Selector>

        <Selector
          etiqueta="Variedad (opcional)"
          valor={valor.variedadCultivoId === null ? '' : String(valor.variedadCultivoId)}
          onCambio={(v) => cambiar({ variedadCultivoId: v === '' ? null : Number(v) })}
          disabled={cultivoBloqueado || !cultivo || cultivo.variedades.length === 0}
          ayuda={
            variedad
              ? [
                  variedad.obtentor,
                  `${variedad.cicloVegetativoDias} días${variedad.cicloPropio ? '' : ' (del cultivo)'}`,
                  `${formatoNumero(variedad.rendimientoTipicoKgHa / 1000, 1)} t/ha${variedad.rendimientoPropio ? '' : ' (del cultivo)'}`,
                ]
                  .filter(Boolean)
                  .join(' · ')
              : undefined
          }
        >
          <option value="">Sin especificar</option>
          {cultivo?.variedades.map((v) => (
            <option key={v.id} value={v.id}>
              {v.nombre}
            </option>
          ))}
        </Selector>

        <Selector
          etiqueta="Modalidad"
          valor={valor.modalidad}
          onCambio={(v) => cambiar({ modalidad: v as ModalidadSiembra })}
        >
          {(Object.keys(NOMBRE_MODALIDAD) as ModalidadSiembra[]).map((m) => (
            <option key={m} value={m}>
              {NOMBRE_MODALIDAD[m]}
            </option>
          ))}
        </Selector>

        {conMes && (
          <Selector
            etiqueta="Mes estimado de inicio"
            valor={String(valor.mesEstimadoInicio)}
            onCambio={(v) => cambiar({ mesEstimadoInicio: Number(v) })}
          >
            {MESES.map((m, i) => (
              <option key={m} value={i + 1}>
                {m.charAt(0).toUpperCase() + m.slice(1)}
                {cultivo?.mesesInicioValidos.includes(i + 1) ? ' (recomendado)' : ''}
              </option>
            ))}
          </Selector>
        )}
      </div>

      <div className="grid gap-3">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <p className="etiqueta-seccion">Marco de plantación y riego</p>
          <Button type="button" variant="ghost" size="sm" onClick={restablecer} disabled={!cultivo}>
            <RotateCcw aria-hidden="true" /> Valores recomendados
          </Button>
        </div>
        {cultivo && <p className="text-[13px] text-muted-foreground">Recomendado: {recomendado}.</p>}

        <div className="grid items-start gap-4 sm:grid-cols-2">
          <CampoFormulario
            etiqueta="Distancia entre surcos (cm)"
            inputMode="decimal"
            value={valor.distanciaEntreSurcosCm}
            onChange={(e) => cambiar({ distanciaEntreSurcosCm: e.target.value })}
            error={errores['marco.distanciaEntreSurcosCm']}
            ayuda="De centro a centro. Es también el ancho del bordo."
          />
          <CampoFormulario
            etiqueta="Distancia entre plantas (cm)"
            inputMode="decimal"
            value={valor.distanciaEntrePlantasCm}
            onChange={(e) => cambiar({ distanciaEntrePlantasCm: e.target.value })}
            error={errores['marco.distanciaEntrePlantasCm']}
          />
          <CampoFormulario
            etiqueta="Hileras por bordo"
            inputMode="numeric"
            value={valor.hilerasPorBordo}
            onChange={(e) => cambiar({ hilerasPorBordo: e.target.value })}
            error={errores['marco.hilerasPorBordo']}
          />
          <Selector etiqueta="Riego" valor={valor.riego} onCambio={(v) => elegirRiego(v as TipoRiego)}>
            <option value="Goteo">Goteo{cultivo?.riegoRecomendado === 'Goteo' ? ' (recomendado)' : ''}</option>
            <option value="Surco">Surco{cultivo?.riegoRecomendado === 'Surco' ? ' (recomendado)' : ''}</option>
          </Selector>
          {valor.riego === 'Goteo' && (
            <Selector
              etiqueta="Líneas de cinta por bordo"
              valor={valor.lineasCintaPorBordo}
              onCambio={(v) => cambiar({ lineasCintaPorBordo: v })}
            >
              <option value="1">1</option>
              <option value="2">2</option>
            </Selector>
          )}
        </div>
      </div>
    </fieldset>
  )
}
