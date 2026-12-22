using System.Text.Json;

namespace SAA.Application.Common.Auditoria;

/// <summary>
/// Arma el JSON de la columna details de registro_auditoria a partir de un objeto anónimo:
///   DetallesAuditoria.Json(new { motivo = "credenciales_invalidas" })  →  {"motivo":"credenciales_invalidas"}
///
/// Regla: NUNCA se guardan contraseñas, hashes ni tokens en la bitácora.
/// </summary>
public static class DetallesAuditoria
{
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web);

    public static string Json(object? datos) => datos is null ? "{}" : JsonSerializer.Serialize(datos, Opciones);
}
