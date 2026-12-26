import { useMemo } from 'react'
import { advertencias, calcularInsumos, recomendarCinta, validarEscenario } from '@/lib/calculadoraInsumos'
import { marcoDe, type Escenario } from '@/lib/escenarioCultivo'
import type { TipoCultivo } from '@/types/cultivo'

/**
 * Recalcula los insumos en el navegador cada vez que cambia un valor (RNF02: sin ida y vuelta al servidor).
 * mesInicio null = no se advierte por el mes (simulador o ciclo ya sembrado).
 */
export function useSimulacion(escenario: Escenario | null, cultivo: TipoCultivo | undefined, superficieHa: number, conMes: boolean) {
  return useMemo(() => {
    if (!escenario || !cultivo) return { marco: null, insumos: null, error: null, avisos: [], cinta: null }
    const marco = marcoDe(escenario)
    const error = validarEscenario(superficieHa, marco, escenario.riego)
    return {
      marco,
      insumos: error
        ? null
        : calcularInsumos(superficieHa, marco, escenario.riego, escenario.modalidad, cultivo.pesoMilSemillasG, cultivo.poderGerminativoPct),
      error,
      avisos: advertencias(cultivo, escenario.riego, escenario.modalidad, conMes ? escenario.mesEstimadoInicio : null),
      cinta: recomendarCinta(cultivo, escenario.riego),
    }
  }, [escenario, cultivo, superficieHa, conMes])
}
