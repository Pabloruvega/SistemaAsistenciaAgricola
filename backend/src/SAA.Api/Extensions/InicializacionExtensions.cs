using SAA.Application.Features.Usuarios.Commands.InicializarSuperAdministrador;

namespace SAA.Api.Extensions;

/// <summary>Tareas que se ejecutan una vez al arrancar la API, antes de atender requests.</summary>
public static class InicializacionExtensions
{
    /// <summary>
    /// Crea el primer Super Administrador desde las variables SUPERADMIN_EMAIL,
    /// SUPERADMIN_PASSWORD y SUPERADMIN_NOMBRE (en desarrollo, con user-secrets).
    /// Si falla (por ejemplo, la migración no está aplicada), lo registra y la API arranca igual:
    /// así /api/health sigue respondiendo y se puede diagnosticar.
    /// </summary>
    public static async Task InicializarSuperAdministradorAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<InicializarSuperAdministradorHandler>>();
        var handler = scope.ServiceProvider.GetRequiredService<InicializarSuperAdministradorHandler>();

        var command = new InicializarSuperAdministradorCommand(
            app.Configuration["SUPERADMIN_EMAIL"],
            app.Configuration["SUPERADMIN_PASSWORD"],
            app.Configuration["SUPERADMIN_NOMBRE"]);

        try
        {
            var resultado = await handler.Handle(command);
            switch (resultado)
            {
                case ResultadoInicializacion.Creado:
                    logger.LogInformation("Super Administrador inicial creado: {Email}", command.Email);
                    break;
                case ResultadoInicializacion.SinConfiguracion:
                    logger.LogWarning("No hay Super Administrador y faltan SUPERADMIN_EMAIL / SUPERADMIN_PASSWORD.");
                    break;
                // YaExistia: es el caso normal en cada reinicio, no se registra nada
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo inicializar el Super Administrador: {Mensaje}", ex.Message);
        }
    }
}
