/**
 * Cita de la fuente de los datos del pronóstico. Open-Meteo publica sus datos con licencia CC BY 4.0,
 * que exige atribución con enlace; OpenWeatherMap (respaldo) también pide citarlo.
 */
export function AtribucionClima({ proveedor }: { proveedor: string }) {
  const enlace = 'underline underline-offset-2 hover:text-foreground'
  return (
    <p className="text-xs text-muted-foreground">
      Datos meteorológicos:{' '}
      {proveedor === 'OpenWeatherMap' ? (
        <a className={enlace} href="https://openweathermap.org/" target="_blank" rel="noreferrer">
          OpenWeather
        </a>
      ) : (
        <>
          <a className={enlace} href="https://open-meteo.com/" target="_blank" rel="noreferrer">
            Open-Meteo.com
          </a>{' '}
          (
          <a className={enlace} href="https://creativecommons.org/licenses/by/4.0/" target="_blank" rel="noreferrer">
            CC BY 4.0
          </a>
          )
        </>
      )}
      . Las recomendaciones son orientativas y no reemplazan el criterio del ingeniero agrónomo.
    </p>
  )
}
