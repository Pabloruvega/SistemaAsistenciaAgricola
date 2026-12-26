/**
 * El backend devuelve los errores de campos anidados como "marco.DistanciaEntreSurcosCm"
 * (interpretarError solo pasa a minúscula la primera letra). Acá se normaliza cada tramo:
 * "marco.distanciaEntreSurcosCm".
 */
export function normalizarCampos(campos: Record<string, string>): Record<string, string> {
  const resultado: Record<string, string> = {}
  for (const [clave, mensaje] of Object.entries(campos))
    resultado[clave.split('.').map((t) => t.charAt(0).toLowerCase() + t.slice(1)).join('.')] = mensaje
  return resultado
}
