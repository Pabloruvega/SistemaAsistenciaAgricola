using SAA.Application.Features.Clima.Commands.ActualizarMisPreferencias;

namespace SAA.Api.Requests;

/// <summary>Cuerpo de PUT api/perfil/alertas: solo los tipos de alerta que cambian.</summary>
public sealed record ActualizarPreferenciasRequest(IReadOnlyList<CambioPreferencia>? Preferencias);
