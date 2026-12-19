using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Policies;

namespace SAA.Domain.Entities;

/// <summary>
/// Enlace de un solo uso enviado por correo (activación o recuperación).
/// Se guarda solo el HASH del token: el token real viaja únicamente en el correo,
/// así que una copia de la base de datos no permite usar los enlaces.
/// </summary>
public class TokenUsuario : BaseEntity
{
    public int UsuarioId { get; private set; }
    public TipoTokenUsuario Tipo { get; private set; }
    public string HashToken { get; private set; } = string.Empty;
    public DateTimeOffset CreadoEn { get; private set; }
    public DateTimeOffset ExpiraEn { get; private set; }
    public DateTimeOffset? UsadoEn { get; private set; }

    private TokenUsuario() { } // requerido por EF Core

    public static TokenUsuario Crear(int usuarioId, TipoTokenUsuario tipo, string hashToken, DateTimeOffset ahora)
    {
        if (string.IsNullOrWhiteSpace(hashToken))
            throw new DomainRuleException("El token debe guardarse como hash.");

        var vigencia = tipo switch
        {
            TipoTokenUsuario.ActivacionCuenta => PoliticaAcceso.VigenciaActivacion,
            TipoTokenUsuario.RecuperacionContrasena => PoliticaAcceso.VigenciaRecuperacion,
            _ => throw new DomainRuleException("Tipo de token desconocido.")
        };

        return new TokenUsuario
        {
            UsuarioId = usuarioId,
            Tipo = tipo,
            HashToken = hashToken,
            CreadoEn = ahora,
            ExpiraEn = ahora + vigencia
        };
    }

    public bool EstaExpirado(DateTimeOffset ahora) => ahora >= ExpiraEn;
    public bool FueUsado => UsadoEn is not null;
    public bool EsValido(DateTimeOffset ahora) => !FueUsado && !EstaExpirado(ahora);

    /// <summary>
    /// Anula un enlace pendiente sin usarlo (por ejemplo, cuando el usuario pide uno nuevo).
    /// A diferencia de MarcarUsado, no falla si ya estaba usado o vencido.
    /// </summary>
    public void Invalidar(DateTimeOffset ahora)
    {
        if (!FueUsado) UsadoEn = ahora;
    }

    /// <summary>RNF12: el enlace se invalida tras su primer uso.</summary>
    public void MarcarUsado(DateTimeOffset ahora)
    {
        if (FueUsado)
            throw new DomainRuleException("El enlace ya fue utilizado.");
        if (EstaExpirado(ahora))
            throw new DomainRuleException("El enlace expiró.");
        UsadoEn = ahora;
    }
}
