using SAA.Domain.Enums;

namespace SAA.Domain.Services;

/// <summary>
/// Acción técnica recomendada que acompaña cada alerta (RF12). Textos breves, basados en recomendaciones
/// del INTA difundidas en notas de prensa (detalle y fuentes en el documento "Catálogo de cultivos —
/// valores del INTA", sección "Acciones recomendadas"). Son orientativas y no reemplazan el criterio de
/// un ingeniero agrónomo; conviene que uno las valide para cada cultivo.
/// </summary>
public static class AccionesRecomendadas
{
    public static string Para(TipoEventoClimatico evento) => evento switch
    {
        // INTA Ángel Gallardo y Reconquista (2024): regar cuando empieza a bajar la temperatura, suelo húmedo, manta térmica
        TipoEventoClimatico.Helada =>
            "Regá cuando empiece a bajar la temperatura y mantené el suelo húmedo. En cultivos sensibles, cubrí con manta térmica o microtúnel.",
        // INTA (2022): riego, fertilización y manejo fitosanitario; INTA San Pedro: el calor favorece los ácaros
        TipoEventoClimatico.CalorExtremo =>
            "Asegurá el riego para reducir el estrés por calor y revisá el estado sanitario del cultivo: el calor favorece plagas como los ácaros.",
        // INTA Famaillá (2017): desagües limpios y monitoreo de plagas, enfermedades y malezas después de la lluvia
        TipoEventoClimatico.LluviaIntensa =>
            "Revisá y limpiá los canales de desagüe para evitar el anegamiento. Después de la lluvia, monitoreá plagas, enfermedades y malezas.",
        // INTA San Juan (2019): el riego preventivo es la forma de prevenir el daño del viento en hortalizas
        TipoEventoClimatico.VientoFuerte =>
            "Si podés, hacé un riego preventivo antes del viento: es la forma de reducir el daño en hortalizas.",
        _ => "Revisá el estado del cultivo y consultá con tu ingeniero agrónomo."
    };
}
