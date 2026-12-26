import { Droplets } from 'lucide-react'
import { Aviso } from '@/components/Aviso'
import { formatoNumero } from '@/lib/calculadoraInsumos'
import type { Insumos } from '@/types/ciclo'
import type { ModalidadSiembra } from '@/types/cultivo'

interface Props {
  insumos: Insumos | null
  superficieHa: number
  modalidad: ModalidadSiembra
  recomendacionCinta: string | null
  advertencias: string[]
  /** Problema con los datos ingresados: reemplaza al resultado. */
  error?: string | null
}

function Dato({ etiqueta, valor, unidad, destacado }: { etiqueta: string; valor: string; unidad: string; destacado?: boolean }) {
  return (
    <div className={destacado ? 'rounded-xl bg-primary/8 p-4 dark:bg-primary/12' : 'rounded-xl bg-muted p-4'}>
      <dt className="text-[13px] text-muted-foreground">{etiqueta}</dt>
      <dd className="mt-1 font-serif text-2xl tabular-nums">
        {valor} <span className="font-sans text-sm text-muted-foreground">{unidad}</span>
      </dd>
    </div>
  )
}

/** Insumos calculados (RF10) con la recomendación de cinta y las advertencias. Se actualiza al escribir (RF11). */
export function ResultadoInsumos({ insumos, superficieHa, modalidad, recomendacionCinta, advertencias, error }: Props) {
  if (error) return <Aviso tipo="info">{error}</Aviso>
  if (!insumos) return null
  const plantines = modalidad === 'Trasplante'

  return (
    <div className="grid gap-4" aria-live="polite">
      <dl className="grid grid-cols-2 gap-3">
        <Dato
          etiqueta={plantines ? 'Plantines en total' : 'Plantas en total'}
          valor={formatoNumero(insumos.plantasTotales)}
          unidad={plantines ? 'plantines' : 'plantas'}
          destacado
        />
        {insumos.kgSemillaTotal !== null && (
          <Dato etiqueta="Semilla" valor={formatoNumero(insumos.kgSemillaTotal, 2)} unidad="kg" destacado />
        )}
        {insumos.metrosCintaTotal !== null && (
          <Dato etiqueta="Cinta de goteo" valor={formatoNumero(insumos.metrosCintaTotal)} unidad="m" destacado />
        )}
        {insumos.metrosSurcoTotal !== null && (
          <Dato etiqueta="Surcos" valor={formatoNumero(insumos.metrosSurcoTotal)} unidad="m" destacado />
        )}
        <Dato etiqueta="Plantas por hectárea" valor={formatoNumero(insumos.plantasPorHa)} unidad="/ha" />
        <Dato etiqueta="Bordo por hectárea" valor={formatoNumero(insumos.metrosBordoPorHa)} unidad="m/ha" />
      </dl>

      {recomendacionCinta && (
        <p className="flex items-center gap-2 text-sm">
          <Droplets className="size-4 text-primary" aria-hidden="true" />
          {recomendacionCinta}
        </p>
      )}

      {advertencias.map((a) => (
        <Aviso key={a} tipo="advertencia">
          {a}
        </Aviso>
      ))}

      <p className="text-[13px] text-muted-foreground">
        Calculado sobre {formatoNumero(superficieHa, 4)} ha. No descuenta cabeceras ni caminos internos: es una estimación
        levemente por exceso.
      </p>
    </div>
  )
}
