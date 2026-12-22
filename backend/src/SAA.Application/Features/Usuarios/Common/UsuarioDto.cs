using SAA.Domain.Entities;

namespace SAA.Application.Features.Usuarios.Common;

/// <summary>Datos del usuario que ve el frontend. Nunca incluye el hash ni datos de seguridad.</summary>
public sealed record UsuarioDto(int Id, string NombreCompleto, string Email, string Rol, bool EmailConfirmado, DateTimeOffset FechaAlta)
{
    public static UsuarioDto Desde(Usuario usuario, string nombreRol) => new(
        usuario.Id,
        usuario.NombreCompleto,
        usuario.Email.Value,
        nombreRol,
        usuario.EmailConfirmado,
        usuario.FechaAlta);
}
