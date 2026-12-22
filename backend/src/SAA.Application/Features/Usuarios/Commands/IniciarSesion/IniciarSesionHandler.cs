using MediatR;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Usuarios.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Usuarios.Commands.IniciarSesion;

/// <summary>
/// RF02 / RNF10. Orquesta; las reglas de bloqueo viven en Usuario.IntentarIniciarSesion.
///
/// Dos detalles de seguridad:
/// 1. Mensaje genérico: nunca se dice si falló el correo o la contraseña (evita enumerar usuarios).
/// 2. Tiempo parejo: si el correo no existe, igual se verifica un hash falso, para que la respuesta
///    tarde lo mismo que con un correo real y no se pueda deducir qué correos están registrados.
/// </summary>
public sealed class IniciarSesionHandler(
    IUsuarioRepositorio usuarios,
    IPasswordHasher hasher,
    ITokenService tokens,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<IniciarSesionCommand, IniciarSesionResponse>
{
    public const string MensajeCredencialesInvalidas = "Correo o contraseña incorrectos.";

    // Hash de una contraseña que nadie tiene; se calcula una sola vez por proceso
    private static string? _hashFalso;

    public async Task<IniciarSesionResponse> Handle(IniciarSesionCommand command, CancellationToken ct)
    {
        var ahora = reloj.AhoraUtc;

        // 1. Buscar el usuario. Un correo mal escrito se trata como inexistente.
        var usuario = TryCrearEmail(command.Email) is { } email
            ? await usuarios.ObtenerPorEmailAsync(email, ct)
            : null;

        if (usuario is null)
        {
            _hashFalso ??= hasher.Hash(Guid.NewGuid().ToString());
            hasher.Verificar(command.Contrasena, _hashFalso); // solo para igualar el tiempo de respuesta
            throw new NoAutorizadoException(MensajeCredencialesInvalidas);
        }

        // 2. Si está bloqueada ni se verifica la contraseña; si no, se verifica con BCrypt
        var contrasenaCorrecta = !usuario.EstaBloqueado(ahora) && hasher.Verificar(command.Contrasena, usuario.HashContrasena);

        // 3. La regla vive en el dominio: suma intentos, bloquea al quinto o reinicia el contador
        var resultado = usuario.IntentarIniciarSesion(contrasenaCorrecta, ahora);

        // 4. Guardar SIEMPRE (también si falló): el contador de intentos tiene que persistir
        await unitOfWork.SaveChangesAsync(ct);

        return resultado switch
        {
            ResultadoInicioSesion.Exitoso => CrearRespuesta(usuario),
            ResultadoInicioSesion.CuentaBloqueada => throw new NoAutorizadoException(
                $"La cuenta está bloqueada por intentos fallidos. Intentá de nuevo en {usuario.MinutosRestantesBloqueo(ahora)} minutos."),
            ResultadoInicioSesion.CuentaNoActivada => throw new ProhibidoException(
                "La cuenta todavía no fue activada. Revisá tu correo y usá el enlace de activación."),
            _ => throw new NoAutorizadoException(MensajeCredencialesInvalidas)
        };
    }

    private IniciarSesionResponse CrearRespuesta(Usuario usuario)
    {
        var nombreRol = usuario.Rol?.Nombre
            ?? throw new InvalidOperationException("El repositorio debe cargar el Rol del usuario.");
        var token = tokens.GenerarToken(usuario, nombreRol);
        return new IniciarSesionResponse(token.Token, token.ExpiraEn, UsuarioDto.Desde(usuario, nombreRol));
    }

    private static Email? TryCrearEmail(string valor)
    {
        try { return Email.Crear(valor); }
        catch (DomainRuleException) { return null; }
    }
}
