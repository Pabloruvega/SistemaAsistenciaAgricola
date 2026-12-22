import { api } from '@/lib/api'
import type { PaginaAuditoria } from '@/types/auditoria'

/** AuditoriaController (api/auditoria): solo Super Administrador. */

export interface FiltroAuditoria {
  pagina: number
  tamanoPagina: number
  accion?: string
  soloSeguridad?: boolean
}

export const listarAuditoria = (filtro: FiltroAuditoria) =>
  api
    .get<PaginaAuditoria>('/api/auditoria', {
      // axios arma el query string; los valores vacíos no se envían
      params: {
        pagina: filtro.pagina,
        tamanoPagina: filtro.tamanoPagina,
        accion: filtro.accion || undefined,
        soloSeguridad: filtro.soloSeguridad || undefined,
      },
    })
    .then((r) => r.data)
