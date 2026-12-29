using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Resend;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Middleware;
using SAA.Infrastructure.Persistence;
using SAA.Infrastructure.Repositories;
using SAA.Infrastructure.Services;
using SAA.Infrastructure.Services.Clima;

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
        //    MapEnum: los enums de C# se guardan en enums nativos de PostgreSQL (audit_action, access_level, cycle_status, climate_event, product_type, measurement_unit).
        //    Desde EF 9 se registran acá, dentro de UseNpgsql, y la migración crea los tipos.
        services.AddDbContext<SaaDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql
                .UseNetTopologySuite()
                .MapEnum<AccionAuditoria>("audit_action")
                .MapEnum<NivelAcceso>("access_level")
                .MapEnum<EstadoCiclo>("cycle_status")
                .MapEnum<TipoEventoClimatico>("climate_event")
                .MapEnum<TipoProducto>("product_type")
                .MapEnum<UnidadMedida>("measurement_unit")));

        // 2. Unidad de trabajo: es el mismo DbContext de la request
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<SaaDbContext>());

        // 3. Repositorios (Scoped)
        services.AddScoped<ITipoCultivoRepositorio, TipoCultivoRepositorio>();
        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        services.AddScoped<IRolRepositorio, RolRepositorio>();
        services.AddScoped<ITokenUsuarioRepositorio, TokenUsuarioRepositorio>();
        services.AddScoped<IRegistroAuditoriaRepositorio, RegistroAuditoriaRepositorio>();
        services.AddScoped<ILoteRepositorio, LoteRepositorio>();
        services.AddScoped<ICicloProductivoRepositorio, CicloProductivoRepositorio>();
        services.AddScoped<IAlertaClimaticaRepositorio, AlertaClimaticaRepositorio>();
        services.AddScoped<IPreferenciaAlertaRepositorio, PreferenciaAlertaRepositorio>();
        services.AddScoped<IProductoCatalogoRepositorio, ProductoCatalogoRepositorio>();
        services.AddScoped<IAplicacionRepositorio, AplicacionRepositorio>();
        services.AddScoped<ICalculadoraSuperficie, CalculadoraSuperficiePostGis>();

        // Georef (datos administrativos del lote): HttpClient tipado con URL base y tiempo de espera
        var georef = configuration.GetSection(GeorefOptions.Seccion).Get<GeorefOptions>() ?? new GeorefOptions();
        services.AddHttpClient<IGeorefService, GeorefService>(cliente =>
        {
            cliente.BaseAddress = new Uri(georef.UrlBase);
            cliente.Timeout = TimeSpan.FromSeconds(georef.TimeoutSegundos);
        });

        // Pronóstico del tiempo (Fase 4, RNF20): Open-Meteo y, si hay clave, OpenWeatherMap de respaldo.
        // El orden de registro de los IProveedorPronostico es el orden en que se prueban.
        var openMeteo = configuration.GetSection(OpenMeteoOptions.Seccion).Get<OpenMeteoOptions>() ?? new OpenMeteoOptions();
        services.AddHttpClient<OpenMeteoProveedor>(cliente =>
        {
            cliente.BaseAddress = new Uri(openMeteo.UrlBase);
            cliente.Timeout = TimeSpan.FromSeconds(openMeteo.TimeoutSegundos);
        });
        services.AddTransient<IProveedorPronostico>(sp => sp.GetRequiredService<OpenMeteoProveedor>());

        services.AddOptions<OpenWeatherMapOptions>().Bind(configuration.GetSection(OpenWeatherMapOptions.Seccion));
        var owm = configuration.GetSection(OpenWeatherMapOptions.Seccion).Get<OpenWeatherMapOptions>() ?? new OpenWeatherMapOptions();
        if (owm.EstaConfigurado)
        {
            services.AddHttpClient<OpenWeatherMapProveedor>(cliente =>
            {
                cliente.BaseAddress = new Uri(owm.UrlBase);
                cliente.Timeout = TimeSpan.FromSeconds(owm.TimeoutSegundos);
            });
            services.AddTransient<IProveedorPronostico>(sp => sp.GetRequiredService<OpenWeatherMapProveedor>());
        }
        services.AddScoped<IServicioPronostico, PronosticoConRespaldo>();

        // Temperaturas pasadas para corregir la fecha de cosecha (RF16), con caché en memoria
        services.AddMemoryCache();
        services.AddHttpClient<IServicioClimaHistorico, OpenMeteoHistorico>(cliente =>
        {
            cliente.BaseAddress = new Uri(openMeteo.UrlArchivo);
            cliente.Timeout = TimeSpan.FromSeconds(openMeteo.TimeoutArchivoSegundos);
        });

        // 4. Servicios externos (contratos de Application/Contracts/Infrastructure)
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Seccion))
            .Validate(o => o.Key.Length >= JwtOptions.LongitudMinimaClave,
                $"Falta Jwt:Key o tiene menos de {JwtOptions.LongitudMinimaClave} caracteres. " +
                "En desarrollo: dotnet user-secrets (ver README). En producción: variable de entorno Jwt__Key.")
            .Validate(o => o.ExpiracionHoras > 0, "Jwt:ExpiracionHoras debe ser mayor que cero.")
            .ValidateOnStart(); // si falta la clave, la API no arranca (mejor que fallar en el primer login)

        services.AddOptions<AppOptions>().Bind(configuration.GetSection(AppOptions.Seccion));

        services.AddSingleton<IReloj, RelojSistema>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IGeneradorTokenSeguro, GeneradorTokenSeguro>();
        services.AddScoped<ITokenService, JwtTokenService>();

        // Correo: si hay API key de Resend (producción) se envía de verdad; si no (desarrollo), se escribe en la consola.
        // Cambiar de proveedor o de remitente es configuración, no código.
        var resend = configuration.GetSection(CorreoResendOptions.Seccion).Get<CorreoResendOptions>() ?? new CorreoResendOptions();
        services.AddOptions<CorreoResendOptions>().Bind(configuration.GetSection(CorreoResendOptions.Seccion));
        if (resend.EstaConfigurado)
        {
            services.AddResend(o => o.ApiToken = resend.ApiKey);
            services.AddScoped<IEmailService, ResendEmailService>();
            services.AddScoped<INotificadorAlertas, ResendNotificadorAlertas>();
        }
        else
        {
            services.AddScoped<IEmailService, ConsolaEmailService>();
            services.AddScoped<INotificadorAlertas, ConsolaNotificadorAlertas>();
        }

        // 5. Manejo global de errores → ProblemDetails (RFC 7807)
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
