using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SAA.Application.Common.Behaviors;
using SAA.Application.Features.Clima.Common;

namespace SAA.Application;

/// <summary>
/// Registra los servicios de la capa de Aplicación. Program.cs solo llama a AddApplication().
/// MediatR encuentra solos todos los Handlers del ensamblado y FluentValidation todos los Validators:
/// al agregar un caso de uso nuevo no hay que tocar este archivo.
/// </summary>
public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var ensamblado = typeof(ApplicationServiceRegistration).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(ensamblado);
            // Se ejecuta ANTES de cada Handler (Unidad 5, punto 6.4)
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(ensamblado);

        // Estado del servicio de pronóstico entre vueltas del monitoreo (RNF20, RNF21)
        services.AddSingleton<SeguimientoServicioClima>();

        return services;
    }
}
