using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Middleware;
using SAA.Infrastructure.Persistence;
using SAA.Infrastructure.Repositories;
using SAA.Infrastructure.Services;

namespace SAA.Infrastructure;

/// <summary>
/// Conecta los puertos con sus adaptadores concretos (Unidad 4, punto 6).
/// Program.cs solo llama a AddInfrastructure(): no conoce las clases de esta capa.
/// </summary>
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // RNF25: la cadena de conexión NO está en el código. En desarrollo se carga con
        // "dotnet user-secrets"; en producción, con la variable de entorno ConnectionStrings__Default.
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "Falta la cadena de conexión 'Default'. En desarrollo: dotnet user-secrets (ver README). " +
                "En producción: variable de entorno ConnectionStrings__Default en el servicio.");

        // 1. DbContext (Scoped: una instancia por request HTTP)
        services.AddDbContext<SaaDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite()));

        // 2. Unidad de trabajo: es el mismo DbContext de la request
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<SaaDbContext>());

        // 3. Repositorios (Scoped)
        services.AddScoped<ITipoCultivoRepositorio, TipoCultivoRepositorio>();
        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        services.AddScoped<IRolRepositorio, RolRepositorio>();
        services.AddScoped<ITokenUsuarioRepositorio, TokenUsuarioRepositorio>();

        // 4. Servicios externos (contratos de Application/Contracts/Infrastructure)
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Seccion))
            .Validate(o => o.Key.Length >= JwtOptions.LongitudMinimaClave,
                $"Falta Jwt:Key o tiene menos de {JwtOptions.LongitudMinimaClave} caracteres. " +
                "En desarrollo: dotnet user-secrets (ver README). En producción: variable de entorno Jwt__Key.")
            .Validate(o => o.ExpiracionHoras > 0, "Jwt:ExpiracionHoras debe ser mayor que cero.")
            .ValidateOnStart(); // si falta la clave, la API no arranca (mejor que fallar en el primer login)

        services.AddSingleton<IReloj, RelojSistema>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IGeneradorTokenSeguro, GeneradorTokenSeguro>();
        services.AddScoped<ITokenService, JwtTokenService>();

        // 5. Manejo global de errores → ProblemDetails (RFC 7807)
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
