import { api } from '@/lib/api'
import type { AlertaClimatica, EstadoServicioClima, PreferenciaAlerta, PronosticoLote } from '@/types/clima'

/** ClimaController y AlertasController (Fase 4). */

/** Pronóstico de 1 a 5 días con los riesgos para el cultivo del ciclo activo. 503 si no responde ningún proveedor. */
export const obtenerPronostico = (loteId: number, dias = 3) =>
  api.get<PronosticoLote>(`/api/lotes/${loteId}/pronostico`, { params: { dias } }).then((r) => r.data)

/** Últimas alertas del lote, la más reciente primero. */
export const listarAlertas = (loteId: number, limite = 20) =>
  api.get<AlertaClimatica[]>(`/api/lotes/${loteId}/alertas`, { params: { limite } }).then((r) => r.data)

/** RNF21: si el monitoreo climático está funcionando. */
export const obtenerEstadoClima = () => api.get<EstadoServicioClima>('/api/clima/estado').then((r) => r.data)

/** HU-13: las 4 preferencias del usuario autenticado (sin configurar = todo activado). */
export const obtenerMisPreferencias = () =>
  api.get<PreferenciaAlerta[]>('/api/perfil/alertas').then((r) => r.data)

/** Se envían solo los tipos que cambiaron; vuelven las 4. */
export const actualizarMisPreferencias = (preferencias: Pick<PreferenciaAlerta, 'evento' | 'email' | 'push'>[]) =>
  api.put<PreferenciaAlerta[]>('/api/perfil/alertas', { preferencias }).then((r) => r.data)
