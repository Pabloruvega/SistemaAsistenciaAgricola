import { api } from '@/lib/api'
import type { TipoCultivo } from '@/types/cultivo'

/** CultivosController (api/cultivos): catálogo de cultivos activos con sus variedades. Solo lectura. */
export const listarCultivos = () => api.get<TipoCultivo[]>('/api/cultivos').then((r) => r.data)
