using MediatR;
using Microsoft.Extensions.Options;
using SAA.Application.Features.Clima.Commands.MonitorearClima;

namespace SAA.Api.BackgroundServices;

/// <summary>Sección "MonitoreoClimatico" de la configuración. Los valores por defecto cumplen RNF06.</summary>
public sealed class MonitoreoClimaticoOptions
{
    public const string Seccion = "MonitoreoClimatico";

    /// <summary>En desarrollo se puede apagar con MonitoreoClimatico__Habilitado=false.</summary>
    public bool Habilitado { get; set; } = true;
    public int IntervaloMinutos { get; set; } = 30;
    public int DiasPronostico { get; set; } = 3;

    /// <summary>Contingencia C01: mientras el pronóstico no responde, se reintenta cada 5 minutos.</summary>
    public int ReintentoMinutos { get; set; } = 5;

    /// <summary>Espera antes de la primera vuelta, para no consultar las APIs en el arranque mismo.</summary>
    public int DemoraInicialSegundos { get; set; } = 60;
}

/// <summary>
/// Proceso en segundo plano (RNF06): cada 30 minutos ejecuta una vuelta del monitoreo climático.
/// Si en una vuelta no respondió ningún proveedor, la siguiente es a los 5 minutos (RNF20, C01).
/// Cada vuelta usa su propio scope (DbContext nuevo). Un error en una vuelta se registra y no detiene
/// la API ni las vueltas siguientes (RNF21).
/// </summary>
public sealed class MonitorClimaticoWorker(
    IServiceScopeFactory scopes,
    IOptions<MonitoreoClimaticoOptions> opciones,
    ILogger<MonitorClimaticoWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var o = opciones.Value;
        if (!o.Habilitado)
        {
            logger.LogInformation("Monitoreo climático desactivado por configuración.");
            return;
        }

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(Math.Max(0, o.DemoraInicialSegundos)), stoppingToken);
            while (!stoppingToken.IsCancellationRequested)
            {
                var caido = await EjecutarVueltaAsync(o.DiasPronostico, stoppingToken);
                var espera = caido ? o.ReintentoMinutos : o.IntervaloMinutos;
                await Task.Delay(TimeSpan.FromMinutes(Math.Max(1, espera)), stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // la API se está apagando
        }
    }

    /// <summary>Devuelve true si el pronóstico no respondió en esta vuelta.</summary>
    private async Task<bool> EjecutarVueltaAsync(int dias, CancellationToken ct)
    {
        try
        {
            using var scope = scopes.CreateScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            var r = await sender.Send(new MonitorearClimaCommand(dias), ct);
            logger.LogInformation("Monitoreo climático: {Ciclos} ciclos en curso, {Alertas} alertas nuevas, {Emails} correos enviados",
                r.CiclosRevisados, r.AlertasNuevas, r.EmailsEnviados);
            if (r.LotesSinPronostico.Count > 0)
                logger.LogWarning("Monitoreo climático: sin pronóstico para los lotes {Lotes}; se reintenta en la próxima vuelta",
                    string.Join(", ", r.LotesSinPronostico));
            if (r.AvisoAdministradorEnviado)
                logger.LogWarning("Monitoreo climático: el pronóstico no responde hace más de 30 minutos; se avisó al Super Administrador");
            return r.ServicioDisponible == false;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Falló una vuelta del monitoreo climático; se reintenta en la próxima");
            return false;
        }
    }
}
