using SAA.Domain.Enums;

namespace SAA.Application.Features.Clima.Common;

/// <summary>Una fila de la pantalla de preferencias: un tipo de alerta y sus dos canales.</summary>
public sealed record PreferenciaAlertaDto(TipoEventoClimatico Evento, string Titulo, bool Email, bool Push);
