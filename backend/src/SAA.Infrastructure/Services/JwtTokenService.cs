using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Entities;

namespace SAA.Infrastructure.Services;

/// <summary>
/// Implementación JWT del contrato ITokenService (Unidad 6, punto 5.4).
/// El token lleva solo datos de identidad: id, nombre, email y rol. Nunca la contraseña
/// ni datos sensibles, porque el payload solo está codificado en Base64, no cifrado.
/// </summary>
public sealed class JwtTokenService(IOptions<JwtOptions> opciones, IReloj reloj) : ITokenService
{
    private readonly JwtOptions _opciones = opciones.Value;

    public TokenAcceso GenerarToken(Usuario usuario, string nombreRol)
    {
        var ahora = reloj.AhoraUtc;
        var expira = ahora.AddHours(_opciones.ExpiracionHoras); // siempre UTC

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.NombreCompleto),
            new(ClaimTypes.Email, usuario.Email.Value),
            new(ClaimTypes.Role, nombreRol)
        };

        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opciones.Key));
        var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _opciones.Issuer,
            audience: _opciones.Audience,
            claims: claims,
            notBefore: ahora.UtcDateTime,
            expires: expira.UtcDateTime,
            signingCredentials: credenciales);

        return new TokenAcceso(new JwtSecurityTokenHandler().WriteToken(token), expira);
    }
}
