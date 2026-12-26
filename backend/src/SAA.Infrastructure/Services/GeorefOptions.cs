namespace SAA.Infrastructure.Services;

/// <summary>Sección "Georef" de la configuración. Los valores por defecto sirven tal cual.</summary>
public sealed class GeorefOptions
{
    public const string Seccion = "Georef";

    /// <summary>API pública y gratuita; no requiere clave.</summary>
    public string UrlBase { get; set; } = "https://apis.datos.gob.ar/georef/api/v2.0/";

    /// <summary>SUPUESTO: 5 segundos, para no trabar la pantalla si el servicio está lento (C08). Ajustable.</summary>
    public int TimeoutSegundos { get; set; } = 5;
}
