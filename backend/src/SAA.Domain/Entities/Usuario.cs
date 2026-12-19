using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Policies;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Entities;

/// <summary>
/// Usuario del sistema (tabla usuario). Concentra las reglas de acceso:
/// bloqueo tras intentos fallidos (RF02, RNF10) y activación de cuenta (RF01).
/// No conoce BCrypt: recibe el hash ya calculado y el resultado de la verificación.
/// </summary>
public class Usuario : BaseEntity
{
    public const int LongitudMaximaNombre = 150;

    public string NombreCompleto { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public string HashContrasena { get; private set; } = string.Empty;

    public int RolId { get; private set; }
    public Rol? Rol { get; private set; }

    public bool EmailConfirmado { get; private set; }
    public int IntentosFallidos { get; private set; }
    public DateTimeOffset? BloqueadoHasta { get; private set; }
    public DateTimeOffset FechaAlta { get; private set; }

    private Usuario() { } // requerido por EF Core

    /// <summary>
    /// Alta de usuario (RF01). La cuenta nace sin activar: el usuario debe confirmar
    /// su correo con el enlace de activación antes de poder iniciar sesión.
    /// </summary>
    public static Usuario Crear(string nombreCompleto, Email email, string hashContrasena, int rolId, DateTimeOffset ahora)
    {
        var usuario = new Usuario
        {
            Email = email ?? throw new DomainRuleException("El correo electrónico es obligatorio."),
            HashContrasena = ValidarHash(hashContrasena),
            RolId = rolId,
            FechaAlta = ahora,
            EmailConfirmado = false
        };
        usuario.CambiarNombre(nombreCompleto);
        return usuario;
    }

    /// <summary>
    /// Alta del Super Administrador inicial desde variables de entorno.
    /// Nace activado porque no hay nadie que pueda enviarle un enlace.
    /// </summary>
    public static Usuario CrearSuperAdministradorInicial(string nombreCompleto, Email email, string hashContrasena, int rolId, DateTimeOffset ahora)
    {
        var usuario = Crear(nombreCompleto, email, hashContrasena, rolId, ahora);
        usuario.EmailConfirmado = true;
        return usuario;
    }

    // ---------- Inicio de sesión (RF02) ----------

    public bool EstaBloqueado(DateTimeOffset ahora) => BloqueadoHasta is { } hasta && hasta > ahora;

    /// <summary>Minutos que faltan para el desbloqueo, redondeados hacia arriba (HU-02).</summary>
    public int MinutosRestantesBloqueo(DateTimeOffset ahora) =>
        EstaBloqueado(ahora) ? (int)Math.Ceiling((BloqueadoHasta!.Value - ahora).TotalMinutes) : 0;

    /// <summary>
    /// Aplica las reglas de acceso a un intento. La verificación del hash la hace la capa
    /// de aplicación (BCrypt) y llega aquí como booleano.
    /// Orden de las reglas:
    ///   1. Si la cuenta está bloqueada, se rechaza sin evaluar la contraseña.
    ///   2. Si la contraseña es incorrecta, se suma un intento; al llegar a 5, se bloquea 15 minutos.
    ///   3. Si es correcta pero la cuenta no está activada, se rechaza (sin sumar intento).
    ///   4. Si es correcta, se reinicia el contador.
    /// </summary>
    public ResultadoInicioSesion IntentarIniciarSesion(bool contrasenaCorrecta, DateTimeOffset ahora)
    {
        if (EstaBloqueado(ahora))
            return ResultadoInicioSesion.CuentaBloqueada;

        if (!contrasenaCorrecta)
        {
            IntentosFallidos++;
            if (IntentosFallidos >= PoliticaAcceso.MaximoIntentosFallidos)
            {
                BloqueadoHasta = ahora + PoliticaAcceso.DuracionBloqueo;
                IntentosFallidos = 0;
                return ResultadoInicioSesion.CuentaBloqueada;
            }
            return ResultadoInicioSesion.CredencialesInvalidas;
        }

        if (!EmailConfirmado)
            return ResultadoInicioSesion.CuentaNoActivada;

        IntentosFallidos = 0;
        BloqueadoHasta = null;
        return ResultadoInicioSesion.Exitoso;
    }

    // ---------- Activación y perfil ----------

    /// <summary>RF01: se llama al usar un enlace de activación válido.</summary>
    public void ConfirmarEmail() => EmailConfirmado = true;

    /// <summary>RF04: el usuario puede cambiar su nombre.</summary>
    public void CambiarNombre(string nombreCompleto)
    {
        if (string.IsNullOrWhiteSpace(nombreCompleto))
            throw new DomainRuleException("El nombre completo es obligatorio.");
        if (nombreCompleto.Trim().Length > LongitudMaximaNombre)
            throw new DomainRuleException($"El nombre completo no puede superar los {LongitudMaximaNombre} caracteres.");
        NombreCompleto = nombreCompleto.Trim();
    }

    /// <summary>
    /// RF04: solo el Administrador puede cambiar el correo. Esa autorización la controla
    /// la capa de aplicación; el formato ya lo garantiza el Value Object Email.
    /// </summary>
    public void CambiarEmail(Email nuevoEmail) =>
        Email = nuevoEmail ?? throw new DomainRuleException("El correo electrónico es obligatorio.");

    /// <summary>Cambio o restablecimiento de contraseña. También levanta un bloqueo vigente.</summary>
    public void CambiarContrasena(string nuevoHash)
    {
        HashContrasena = ValidarHash(nuevoHash);
        IntentosFallidos = 0;
        BloqueadoHasta = null;
    }

    private static string ValidarHash(string hash) =>
        string.IsNullOrWhiteSpace(hash)
            ? throw new DomainRuleException("La contraseña debe guardarse como hash.")
            : hash;
}
