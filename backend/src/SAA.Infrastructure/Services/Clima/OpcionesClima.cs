namespace SAA.Infrastructure.Services.Clima;

/// <summary>Sección "OpenMeteo" de la configuración. API gratuita para uso no comercial: no lleva clave.</summary>
public sealed class OpenMeteoOptions
{
    public const string Seccion = "OpenMeteo";
    public string UrlBase { get; set; } = "https://api.open-meteo.com/";
    /// <summary>SUPUESTO: 10 segundos. Lo usa un proceso en segundo plano, no una pantalla. Ajustable.</summary>
    public int TimeoutSegundos { get; set; } = 10;

    /// <summary>API histórica (RF16): temperaturas pasadas para corregir la fecha de cosecha.</summary>
    public string UrlArchivo { get; set; } = "https://archive-api.open-meteo.com/";
    /// <summary>SUPUESTO: 20 segundos, porque la normal pide 10 años de datos diarios. Ajustable.</summary>
    public int TimeoutArchivoSegundos { get; set; } = 20;
}

/// <summary>
/// Sección "OpenWeatherMap" (respaldo). La clave NO va en el código ni en appsettings.json:
/// en desarrollo con dotnet user-secrets y en producción con la variable OpenWeatherMap__ApiKey.
/// Sin clave, el respaldo queda desactivado y solo se usa Open-Meteo.
/// </summary>
public sealed class OpenWeatherMapOptions
{
    public const string Seccion = "OpenWeatherMap";
    public string UrlBase { get; set; } = "https://api.openweathermap.org/";
    public string ApiKey { get; set; } = string.Empty;
    public int TimeoutSegundos { get; set; } = 10;
    public bool EstaConfigurado => !string.IsNullOrWhiteSpace(ApiKey);
}
