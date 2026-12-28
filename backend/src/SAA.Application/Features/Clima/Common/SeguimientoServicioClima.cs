namespace SAA.Application.Features.Clima.Common;

/// <summary>
/// Estado del servicio de pronóstico según las vueltas del monitoreo (RNF20, RNF21, contingencia C01).
/// Se registra como singleton: lo comparten el proceso en segundo plano, la ejecución manual y la consulta de estado.
///
/// Vive en memoria: si la API se reinicia, el estado vuelve a "disponible" y el plazo de 30 minutos empieza
/// de nuevo con la próxima falla. Alcanza para una sola instancia (Railway); con varias habría que guardarlo en la base.
/// </summary>
public sealed class SeguimientoServicioClima
{
    /// <summary>C01: si la falla persiste más de 30 minutos, se avisa al Super Administrador.</summary>
    public static readonly TimeSpan PlazoAviso = TimeSpan.FromMinutes(30);

    private readonly Lock _lock = new();
    private DateTimeOffset? _caidoDesde;
    private DateTimeOffset? _ultimaVerificacion;
    private bool _avisoEnviado;

    public EstadoServicioClima Estado
    {
        get { lock (_lock) return new EstadoServicioClima(_caidoDesde is null, _caidoDesde, _ultimaVerificacion); }
    }

    /// <summary>
    /// Ninguna consulta de la vuelta tuvo respuesta. Devuelve true UNA sola vez por caída: cuando ya pasaron
    /// 30 minutos desde la primera falla. Quien recibe true debe avisar y, si no pudo, llamar a LiberarAviso.
    /// </summary>
    public bool RegistrarFalla(DateTimeOffset ahora)
    {
        lock (_lock)
        {
            _ultimaVerificacion = ahora;
            _caidoDesde ??= ahora;
            if (_avisoEnviado || ahora - _caidoDesde.Value < PlazoAviso) return false;
            _avisoEnviado = true; // se reserva acá para que dos vueltas simultáneas no avisen dos veces
            return true;
        }
    }

    /// <summary>El aviso no se pudo enviar: se vuelve a intentar en la próxima falla.</summary>
    public void LiberarAviso()
    {
        lock (_lock) _avisoEnviado = false;
    }

    /// <summary>
    /// Al menos una consulta respondió. Devuelve el inicio de la caída solo si se había avisado al
    /// Super Administrador, para contarle que el servicio volvió; si no, null.
    /// </summary>
    public DateTimeOffset? RegistrarRecuperacion(DateTimeOffset ahora)
    {
        lock (_lock)
        {
            _ultimaVerificacion = ahora;
            var desde = _avisoEnviado ? _caidoDesde : null;
            _caidoDesde = null;
            _avisoEnviado = false;
            return desde;
        }
    }
}

/// <summary>Lo que ve la pantalla de clima (RNF21). UltimaVerificacion null = todavía no corrió ninguna vuelta.</summary>
public sealed record EstadoServicioClima(bool Disponible, DateTimeOffset? CaidoDesde, DateTimeOffset? UltimaVerificacion);
