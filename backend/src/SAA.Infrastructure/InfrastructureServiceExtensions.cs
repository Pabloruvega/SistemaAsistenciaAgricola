using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Middleware;
using SAA.Infrastructure.Persistence;
using SAA.Infrastructure.Repositories;

namespace SAA.Infrastructure;

/// <summary>
/// Conecta los puertos del dominio con sus adaptadores concretos (Unidad 4, punto 6).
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

        // 4. Manejo global de errores → ProblemDetails (RFC 7807)
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
