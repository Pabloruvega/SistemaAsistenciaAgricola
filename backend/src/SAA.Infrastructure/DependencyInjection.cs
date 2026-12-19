using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SAA.Domain.Cultivos;
using SAA.Infrastructure.Persistence;
using SAA.Infrastructure.Repositories;

namespace SAA.Infrastructure;

/// <summary>
/// Conecta los puertos del dominio con sus adaptadores concretos.
/// La API solo llama a AddInfrastructure(): no conoce las clases de esta capa.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // RNF25: la cadena de conexión NO está en el código. En desarrollo se carga con
        // "dotnet user-secrets"; en producción, con la variable de entorno ConnectionStrings__Default.
        var connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "Falta la cadena de conexión 'Default'. En desarrollo: dotnet user-secrets (ver README). " +
                "En producción: variable de entorno ConnectionStrings__Default en el servicio.");

        services.AddDbContext<SaaDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite()));

        services.AddScoped<ITipoCultivoRepository, TipoCultivoRepository>();

        return services;
    }
}
