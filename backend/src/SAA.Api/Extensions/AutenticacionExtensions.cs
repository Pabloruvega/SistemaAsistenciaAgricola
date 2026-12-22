using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SAA.Infrastructure.Services;

namespace SAA.Api.Extensions;

/// <summary>
/// Configuración de la autenticación JWT Bearer (Unidad 6, punto 5.3).
/// Reutiliza las JwtOptions ya validadas al arrancar, así la clave que firma (JwtTokenService)
/// y la que verifica son siempre la misma.
/// </summary>
public static class AutenticacionExtensions
{
    public static IServiceCollection AddAutenticacionJwt(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((opciones, jwt) =>
            {
                var config = jwt.Value;
                opciones.MapInboundClaims = true; // los claims cortos del token ("role") vuelven a ClaimTypes.Role
                opciones.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = config.Issuer,
                    ValidateAudience = true,
                    ValidAudience = config.Audience,
                    ValidateLifetime = true,                // un token vencido → 401
                    ValidateIssuerSigningKey = true,        // un token modificado → 401
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.Key)),
                    ClockSkew = TimeSpan.FromMinutes(1),    // tolerancia mínima entre relojes
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role         // así funciona [Authorize(Roles = ...)]
                };
            });

        services.AddAuthorization();
        return services;
    }
}
