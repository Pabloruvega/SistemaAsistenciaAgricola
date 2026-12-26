using SAA.Domain.Entities;
using SAA.Domain.Enums;

namespace SAA.Domain.Services;

/// <summary>
/// Servicio de dominio: recomendaciones y advertencias que se muestran al configurar un cultivo
/// (RF10). Lo usan el simulador de bordos y la configuración del ciclo, para que digan lo mismo.
/// Las advertencias no impiden guardar: el productor decide.
/// </summary>
public static class RecomendacionesCultivo
{
    private static readonly string[] NombresMes =
    [
        "enero", "febrero", "marzo", "abril", "mayo", "junio",
        "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"
    ];

    /// <summary>
    /// Tipo de cinta recomendado. En esta versión se basa solo en la distancia entre goteros del
    /// cultivo (glosario del TFT); null si el riego no es por goteo o el cultivo no tiene el dato.
    /// </summary>
    public static string? RecomendarCinta(TipoCultivo cultivo, TipoRiego riego) =>
        riego == TipoRiego.Goteo && cultivo.DistanciaEntreGoterosRecomendadaCm is { } goteros
            ? $"Cinta con goteros cada {goteros:0.##} cm"
            : null;

    /// <summary>Advertencias para el escenario. <paramref name="mesInicio"/> null = no se controla (simulador).</summary>
    public static IReadOnlyList<string> Advertencias(
        TipoCultivo cultivo, TipoRiego riego, ModalidadSiembra modalidad, int? mesInicio = null)
    {
        var advertencias = new List<string>();

        if (riego != cultivo.RiegoRecomendado)
            advertencias.Add($"El riego recomendado para {cultivo.Nombre} es por {Describir(cultivo.RiegoRecomendado)}.");

        if (modalidad == ModalidadSiembra.SiembraDirecta && !cultivo.PermiteCalcularKgSemilla)
            advertencias.Add("Faltan el peso de mil semillas o el poder germinativo del cultivo: no se pueden calcular los kg de semilla.");

        if (mesInicio is { } mes && mes is >= 1 and <= 12 && !cultivo.EsMesDeInicioValido(mes))
            advertencias.Add(
                $"{Capitalizar(NombresMes[mes - 1])} está fuera de los meses de inicio recomendados para " +
                $"{cultivo.Nombre} ({Enumerar(cultivo.MesesInicioValidos.Select(m => NombresMes[m - 1]).ToList())}).");

        return advertencias;
    }

    private static string Describir(TipoRiego riego) => riego switch
    {
        TipoRiego.Goteo => "goteo",
        TipoRiego.Surco => "surco",
        _ => riego.ToString()
    };

    private static string Capitalizar(string texto) => char.ToUpperInvariant(texto[0]) + texto[1..];

    /// <summary>"marzo", "marzo y abril", "marzo, abril y mayo".</summary>
    private static string Enumerar(IReadOnlyList<string> items) => items.Count switch
    {
        0 => string.Empty,
        1 => items[0],
        _ => string.Join(", ", items.Take(items.Count - 1)) + " y " + items[^1]
    };
}
