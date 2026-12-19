namespace SAA.Domain.Constants;

/// <summary>
/// Nombres de los roles predefinidos. Se usan en [Authorize(Roles = ...)] y en el token JWT,
/// por eso no llevan espacios ni tildes.
/// </summary>
public static class NombresRol
{
    public const string Productor = "Productor";
    public const string IngenieroAgronomo = "IngenieroAgronomo";
    public const string Administrador = "Administrador";
    public const string SuperAdministrador = "SuperAdministrador";

    /// <summary>Roles que el Administrador puede asignar al registrar usuarios (RF01).</summary>
    public static readonly IReadOnlyList<string> AsignablesPorAdministrador =
        [Productor, IngenieroAgronomo, Administrador];
}
