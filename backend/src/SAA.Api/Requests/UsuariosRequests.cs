namespace SAA.Api.Requests;

/// <summary>
/// Cuerpos de las requests de administración de usuarios. No incluyen quién ejecuta la acción:
/// el controller lo toma del token, para que nadie pueda hacerse pasar por otro en la bitácora.
/// </summary>
public sealed record RegistrarUsuarioRequest(string NombreCompleto, string Email, string Contrasena, string Rol);

public sealed record CambiarEmailUsuarioRequest(string NuevoEmail);
