using Microsoft.Extensions.DependencyInjection;
using SAA.Application.Features.Insumos.Queries.SimularInsumos;
using SAA.Application.Features.Usuarios.Commands.InicializarSuperAdministrador;

namespace SAA.Application;

/// <summary>
/// Registra los servicios de la capa de Aplicación. Program.cs solo llama a AddApplication().
/// En el paso 1c, aquí se registran MediatR, los Validators y el ValidationBehavior.
/// </summary>
public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<SimularInsumosHandler>();
        services.AddScoped<InicializarSuperAdministradorHandler>();
        return services;
    }
}
