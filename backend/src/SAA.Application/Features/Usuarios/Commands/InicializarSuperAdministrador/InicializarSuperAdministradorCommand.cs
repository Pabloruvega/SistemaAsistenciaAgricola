using MediatR;

namespace SAA.Application.Features.Usuarios.Commands.InicializarSuperAdministrador;

/// <summary>
/// Crea el primer Super Administrador a partir de las variables de entorno
/// SUPERADMIN_EMAIL, SUPERADMIN_PASSWORD y SUPERADMIN_NOMBRE. Se ejecuta al arrancar la API.
/// </summary>
public sealed record InicializarSuperAdministradorCommand(string? Email, string? Contrasena, string? Nombre)
    : IRequest<ResultadoInicializacion>;

/// <summary>Qué pasó al intentar inicializar (se registra en el log al arrancar).</summary>
public enum ResultadoInicializacion
{
    Creado = 1,
    YaExistia = 2,
    SinConfiguracion = 3
}
