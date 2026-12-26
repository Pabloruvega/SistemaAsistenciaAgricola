namespace SAA.Application.Features.Ciclos.Common;

/// <summary>
/// Reglas de forma compartidas por los validadores de ciclos (→ 400). Las reglas que dependen del
/// cultivo (variedad de otro cultivo, cultivo inactivo, cinta con goteo) son del dominio (→ 422).
/// </summary>
internal static class ReglasCiclo
{
    /// <summary>La variedad es opcional; si viene, tiene que ser un id válido.</summary>
    public static bool EsVariedadValida(int? variedadCultivoId) => variedadCultivoId is null or > 0;
}
