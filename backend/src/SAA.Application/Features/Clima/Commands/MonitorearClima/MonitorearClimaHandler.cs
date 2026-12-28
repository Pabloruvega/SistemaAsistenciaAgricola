using System.Text.Json;
using MediatR;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Clima.Common;
using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;
using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Clima.Commands.MonitorearClima;

/// <summary>
/// Por cada ciclo en curso: pronóstico del centro del lote → riesgos (dominio) → alertas nuevas (sin repetir
/// evento y día) → se guardan → un correo por lote a cada usuario con acceso vigente y email confirmado,
/// solo con los tipos de alerta que ese usuario quiere recibir por email (HU-13).
///
/// Degradación controlada (RNF21): si un lote no tiene pronóstico, se anota y se sigue con el resto.
/// Las alertas se guardan ANTES de enviar los correos: si el correo falla, la alerta queda registrada (C02).
///
/// Caída del servicio (RNF20, C01): si los primeros lotes fallan todos seguidos, se corta la vuelta (los
/// demás también fallarían y cada intento espera el timeout de los dos proveedores). Si la falla dura
/// 30 minutos se avisa una vez a los Super Administradores, y otra vez cuando el servicio vuelve.
/// </summary>
public sealed class MonitorearClimaHandler(
    ICicloProductivoRepositorio ciclos,
    ILoteRepositorio lotes,
    ITipoCultivoRepositorio catalogo,
    IUsuarioRepositorio usuarios,
    IAlertaClimaticaRepositorio alertas,
    IPreferenciaAlertaRepositorio preferencias,
    IServicioPronostico pronostico,
    INotificadorAlertas notificador,
    IReloj reloj,
    IUnitOfWork unitOfWork,
    SeguimientoServicioClima seguimiento)
    : IRequestHandler<MonitorearClimaCommand, ResultadoMonitoreo>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>SUPUESTO: 3 lotes seguidos sin respuesta y ninguno con respuesta = servicio caído. Ajustable.</summary>
    public const int FallasParaCortar = 3;

    public async Task<ResultadoMonitoreo> Handle(MonitorearClimaCommand command, CancellationToken ct)
    {
        var enCurso = await ciclos.ListarEnCursoAsync(ct);
        var sinPronostico = new List<int>();
        int alertasNuevas = 0, emails = 0, consultasOk = 0, consultasFallidas = 0;

        for (var i = 0; i < enCurso.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            var ciclo = enCurso[i];
            if (consultasOk == 0 && consultasFallidas >= FallasParaCortar)
            {
                sinPronostico.AddRange(enCurso.Skip(i).Select(c => c.LoteId).Distinct());
                break;
            }
            var lote = await lotes.ObtenerActivoPorIdAsync(ciclo.LoteId, ct);
            if (lote is null) continue;
            var cultivo = await catalogo.ObtenerPorIdAsync(ciclo.Configuracion.TipoCultivoId, ct);

            PronosticoObtenido obtenido;
            try
            {
                obtenido = await pronostico.ObtenerPronosticoAsync(lote.Perimetro.Centro(), command.DiasPronostico, ct);
            }
            catch (ServicioExternoNoDisponibleException)
            {
                consultasFallidas++;
                sinPronostico.Add(lote.Id);
                continue;
            }
            consultasOk++;

            var ahora = reloj.AhoraUtc;
            var nuevas = new List<AlertaClimatica>();
            foreach (var riesgo in EvaluadorRiesgoClimatico.Evaluar(cultivo, obtenido.Dias, UmbralesGenerales.Provisorios))
            {
                if (await alertas.ExisteAsync(ciclo.Id, riesgo.Evento, riesgo.Fecha, ct)) continue;
                var dia = obtenido.Dias.First(d => d.Fecha == riesgo.Fecha);
                var alerta = AlertaClimatica.Crear(lote.Id, ciclo.Id, riesgo, obtenido.Proveedor, Snapshot(dia, obtenido.Proveedor), ahora);
                await alertas.AgregarAsync(alerta, ct);
                nuevas.Add(alerta);
            }
            if (nuevas.Count == 0) continue;

            await unitOfWork.SaveChangesAsync(ct);
            alertasNuevas += nuevas.Count;

            var destinatarios = lote.Accesos.Where(a => a.EstaVigente).Select(a => a.UsuarioId).Distinct().ToList();
            var prefs = await preferencias.ListarDeUsuariosAsync(destinatarios, ct);
            var avisadas = new HashSet<AlertaClimatica>();
            foreach (var usuarioId in destinatarios)
            {
                var usuario = await usuarios.ObtenerPorIdAsync(usuarioId, ct);
                if (usuario is null || !usuario.EmailConfirmado) continue;

                var propias = prefs.Where(p => p.UsuarioId == usuarioId).ToList();
                var paraEl = nuevas.Where(a => PreferenciaAlerta.RecibeEmail(propias, a.Evento)).ToList();
                if (paraEl.Count == 0) continue;

                var aviso = new AvisoAlertas(lote.Id, lote.Nombre, cultivo?.Nombre ?? "Cultivo", obtenido.Proveedor,
                    paraEl.Select(a => new AlertaAvisada(a.Evento, a.FechaEvento, a.ValorPronosticado, a.Umbral, a.AccionRecomendada)).ToList());
                if (await notificador.EnviarEmailAsync(usuario.Email, usuario.NombreCompleto, aviso, ct))
                {
                    emails++;
                    avisadas.UnionWith(paraEl);
                }
            }
            if (avisadas.Count > 0)
            {
                foreach (var a in avisadas) a.MarcarEmailEnviado(reloj.AhoraUtc);
                await unitOfWork.SaveChangesAsync(ct);
            }
        }

        bool? disponible = consultasOk > 0 ? true : consultasFallidas > 0 ? false : null;
        var avisoEnviado = await ActualizarEstadoServicioAsync(disponible, sinPronostico.Count, ct);
        return new ResultadoMonitoreo(enCurso.Count, alertasNuevas, emails, sinPronostico, disponible, avisoEnviado);
    }

    /// <summary>Devuelve true si salió el aviso de caída a algún Super Administrador.</summary>
    private async Task<bool> ActualizarEstadoServicioAsync(bool? disponible, int lotesSinPronostico, CancellationToken ct)
    {
        var ahora = reloj.AhoraUtc;
        if (disponible == true)
        {
            var caidoDesde = seguimiento.RegistrarRecuperacion(ahora);
            if (caidoDesde is not null)
                await AvisarAdministradoresAsync(new AvisoServicioClima(true, caidoDesde.Value, ahora, 0), ct);
            return false;
        }
        if (disponible != false || !seguimiento.RegistrarFalla(ahora)) return false;

        var desde = seguimiento.Estado.CaidoDesde ?? ahora;
        var enviados = await AvisarAdministradoresAsync(new AvisoServicioClima(false, desde, ahora, lotesSinPronostico), ct);
        if (enviados == 0) seguimiento.LiberarAviso(); // se reintenta en la próxima vuelta fallida
        return enviados > 0;
    }

    private async Task<int> AvisarAdministradoresAsync(AvisoServicioClima aviso, CancellationToken ct)
    {
        var admins = (await usuarios.ListarAsync(ct))
            .Where(u => u.Rol?.Nombre == NombresRol.SuperAdministrador && u.EmailConfirmado);
        var enviados = 0;
        foreach (var admin in admins)
            if (await notificador.EnviarAvisoServicioAsync(admin.Email, admin.NombreCompleto, aviso, ct)) enviados++;
        return enviados;
    }

    private static string Snapshot(PronosticoDiario d, string proveedor) => JsonSerializer.Serialize(new
    {
        proveedor,
        fecha = d.Fecha.ToString("yyyy-MM-dd"),
        minimaC = d.MinimaC,
        maximaC = d.MaximaC,
        precipitacionMm = d.PrecipitacionMm,
        rafagaMaximaKmh = d.RafagaMaximaKmh
    }, Json);
}
