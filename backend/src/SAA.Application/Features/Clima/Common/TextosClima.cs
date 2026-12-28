using SAA.Domain.Enums;

namespace SAA.Application.Features.Clima.Common;

/// <summary>Nombres y unidades de los eventos, para los correos y la pantalla.</summary>
public static class TextosClima
{
    public static string Nombre(TipoEventoClimatico e) => e switch
    {
        TipoEventoClimatico.Helada => "Helada",
        TipoEventoClimatico.CalorExtremo => "Calor extremo",
        TipoEventoClimatico.LluviaIntensa => "Lluvia intensa",
        TipoEventoClimatico.VientoFuerte => "Viento fuerte",
        _ => e.ToString()
    };

    public static string Unidad(TipoEventoClimatico e) => e switch
    {
        TipoEventoClimatico.LluviaIntensa => "mm",
        TipoEventoClimatico.VientoFuerte => "km/h",
        _ => "°C"
    };

    /// <summary>"mínima de 1,5 °C (umbral 3 °C)", "lluvia de 35 mm (umbral 30 mm)".</summary>
    public static string Detalle(TipoEventoClimatico e, decimal valor, decimal umbral)
    {
        var u = Unidad(e);
        var que = e switch
        {
            TipoEventoClimatico.Helada => "mínima",
            TipoEventoClimatico.CalorExtremo => "máxima",
            TipoEventoClimatico.LluviaIntensa => "lluvia",
            TipoEventoClimatico.VientoFuerte => "ráfagas",
            _ => "valor"
        };
        return $"{que} de {Numero(valor)} {u} (umbral {Numero(umbral)} {u})";
    }

    // Formatos en español armados a mano: no dependen de que el servidor tenga instalada la cultura es-AR
    private static readonly string[] Dias = ["domingo", "lunes", "martes", "miércoles", "jueves", "viernes", "sábado"];
    private static readonly string[] Meses =
        ["enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"];

    /// <summary>"1,5", "30", "-2,3": hasta un decimal, con coma.</summary>
    public static string Numero(decimal valor) =>
        valor.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

    /// <summary>"lunes 28 de diciembre".</summary>
    public static string Fecha(DateOnly fecha) => $"{Dias[(int)fecha.DayOfWeek]} {fecha.Day} de {Meses[fecha.Month - 1]}";

    /// <summary>
    /// Fecha y hora en hora de Argentina. SUPUESTO: UTC-3 fijo, porque hoy Argentina no aplica horario de verano;
    /// si eso cambiara, este texto quedaría una hora corrido.
    /// </summary>
    public static string FechaHora(DateTimeOffset instante)
    {
        var ar = instante.ToOffset(TimeSpan.FromHours(-3));
        return $"{Fecha(DateOnly.FromDateTime(ar.DateTime))} a las {ar.Hour:00}:{ar.Minute:00} (hora de Argentina)";
    }

    /// <summary>"45 minutos", "2 h 10 min".</summary>
    public static string Duracion(TimeSpan d) =>
        d.TotalMinutes < 60 ? $"{(int)d.TotalMinutes} minutos" : $"{(int)d.TotalHours} h {d.Minutes} min";
}
