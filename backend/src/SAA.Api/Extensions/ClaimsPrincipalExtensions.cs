using System.Security.Claims;
using SAA.Application.Common.Exceptions;

namespace SAA.Api.Extensions;

/// <summary>Lectura de los datos del usuario autenticado desde el token (Unidad 6, punto 6.2).</summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Id del usuario del token. Los endpoints de perfil lo toman de acá y NUNCA del body:
    /// así un usuario no puede modificar el perfil de otro cambiando un número en la request.
    /// </summary>
    public static int ObtenerUsuarioId(this ClaimsPrincipal usuario) =>
        int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : throw new NoAutorizadoException("El token no identifica a un usuario válido.");
}
