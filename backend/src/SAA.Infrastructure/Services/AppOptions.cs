namespace SAA.Infrastructure.Services;

/// <summary>
/// Datos generales de la aplicación (sección "App").
/// UrlFrontend se usa para armar los enlaces de los correos (activación y recuperación).
/// En producción: variable de entorno App__UrlFrontend con la URL de Vercel.
/// </summary>
public sealed class AppOptions
{
    public const string Seccion = "App";

    public string UrlFrontend { get; set; } = "http://localhost:5173";
}
