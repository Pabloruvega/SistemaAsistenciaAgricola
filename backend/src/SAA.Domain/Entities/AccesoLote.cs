using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Domain.Entities;

/// <summary>
/// Entidad asociativa usuario ↔ lote (tabla acceso_lote): quién puede acceder a qué lote,
/// con qué nivel, quién se lo otorgó y cuándo se revocó. No se borra: se revoca (revoked_at).
/// Diagrama de clases del TFT: isOwner() y canEdit() encapsulan las reglas de autorización.
/// </summary>
public class AccesoLote : BaseEntity
{
    public int UsuarioId { get; private set; }
    public Usuario? Usuario { get; private set; }

    public int LoteId { get; private set; }
    public Lote? Lote { get; private set; }

    public NivelAcceso Nivel { get; private set; }
    public DateTimeOffset OtorgadoEn { get; private set; }
    public int OtorgadoPorId { get; private set; }
    public DateTimeOffset? RevocadoEn { get; private set; }

    private AccesoLote() { } // requerido por EF Core

    /// <summary>Lo crea el agregado Lote (Lote.Crear y, en el futuro, Lote.Compartir).</summary>
    internal static AccesoLote Crear(Lote lote, int usuarioId, NivelAcceso nivel, int otorgadoPorId, DateTimeOffset ahora)
    {
        if (usuarioId <= 0) throw new DomainRuleException("El usuario del acceso es obligatorio.");
        if (otorgadoPorId <= 0) throw new DomainRuleException("Quién otorga el acceso es obligatorio.");

        return new AccesoLote
        {
            Lote = lote,
            LoteId = lote.Id,
            UsuarioId = usuarioId,
            Nivel = nivel,
            OtorgadoPorId = otorgadoPorId,
            OtorgadoEn = ahora
        };
    }

    public bool EstaVigente => RevocadoEn is null;

    /// <summary>isOwner() del diagrama de clases.</summary>
    public bool EsPropietario() => EstaVigente && Nivel == NivelAcceso.Propietario;

    /// <summary>canEdit() del diagrama de clases: propietario o asesor.</summary>
    public bool PuedeEditar() => EstaVigente && Nivel is NivelAcceso.Propietario or NivelAcceso.Asesor;

    internal void Revocar(DateTimeOffset ahora)
    {
        if (!EstaVigente) throw new DomainRuleException("El acceso ya estaba revocado.");
        RevocadoEn = ahora;
    }
}
