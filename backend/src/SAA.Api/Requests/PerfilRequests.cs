namespace SAA.Api.Requests;

/// <summary>
/// Cuerpos de las requests de perfil. No incluyen el Id del usuario: lo pone el controller
/// a partir del token, para que nadie pueda editar el perfil de otro.
/// </summary>
public sealed record ActualizarPerfilRequest(string NombreCompleto);

public sealed record CambiarContrasenaRequest(string ContrasenaActual, string NuevaContrasena);
