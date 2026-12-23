using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Entities;

/// <summary>
/// Unidad productiva central del sistema (tabla lote). Es la raíz del agregado: los accesos
/// (AccesoLote) se crean y revocan a través de ella.
///
/// Reglas:
///  - El perímetro siempre es válido (lo garantiza el Value Object Perimetro).
///  - La superficie en hectáreas la calcula PostGIS (RNF03) y llega al dominio ya calculada:
///    cada vez que cambia el perímetro, cambia la superficie (RF06: recálculo automático).
///  - No se borra: se desactiva (RF07, borrado lógico) y se conservan ciclos, historial y auditoría.
/// </summary>
public class Lote : BaseEntity
{
    public const int LongitudMaximaNombre = 150;

    public string Nombre { get; private set; } = string.Empty;
    public Perimetro Perimetro { get; private set; } = null!;

    /// <summary>Superficie en hectáreas, con 4 decimales (decimal(12,4)).</summary>
    public decimal SuperficieHectareas { get; private set; }

    // Datos administrativos (Georef). Opcionales: si Georef no responde se cargan a mano (C08).
    public string? ProvinciaCodigo { get; private set; }
    public string? ProvinciaNombre { get; private set; }
    public string? DepartamentoCodigo { get; private set; }
    public string? DepartamentoNombre { get; private set; }
    public string? MunicipioNombre { get; private set; }
    public string? LocalidadNombre { get; private set; }

    public bool EstaActivo { get; private set; }
    public DateTimeOffset CreadoEn { get; private set; }
    public DateTimeOffset ActualizadoEn { get; private set; }

    private readonly List<AccesoLote> _accesos = [];
    public IReadOnlyCollection<AccesoLote> Accesos => _accesos;

    private Lote() { } // requerido por EF Core

    /// <summary>RF05: quien crea el lote queda como su propietario.</summary>
    public static Lote Crear(string nombre, Perimetro perimetro, decimal superficieHectareas, int creadoPorId, DateTimeOffset ahora)
    {
        ArgumentNullException.ThrowIfNull(perimetro);
        var lote = new Lote
        {
            Nombre = ValidarNombre(nombre),
            Perimetro = perimetro,
            SuperficieHectareas = ValidarSuperficie(superficieHectareas),
            EstaActivo = true,
            CreadoEn = ahora,
            ActualizadoEn = ahora
        };
        lote._accesos.Add(AccesoLote.Crear(lote, creadoPorId, NivelAcceso.Propietario, creadoPorId, ahora));
        return lote;
    }

    public void CambiarNombre(string nombre, DateTimeOffset ahora)
    {
        ExigirActivo();
        Nombre = ValidarNombre(nombre);
        ActualizadoEn = ahora;
    }

    /// <summary>updatePerimeter() del diagrama: perímetro y superficie cambian juntos.</summary>
    public void ActualizarPerimetro(Perimetro perimetro, decimal superficieHectareas, DateTimeOffset ahora)
    {
        ArgumentNullException.ThrowIfNull(perimetro);
        ExigirActivo();
        Perimetro = perimetro;
        SuperficieHectareas = ValidarSuperficie(superficieHectareas);
        ActualizadoEn = ahora;
    }

    public void ActualizarUbicacion(
        string? provinciaCodigo, string? provinciaNombre,
        string? departamentoCodigo, string? departamentoNombre,
        string? municipioNombre, string? localidadNombre,
        DateTimeOffset ahora)
    {
        ExigirActivo();
        ProvinciaCodigo = Opcional(provinciaCodigo, 10, "código de provincia");
        ProvinciaNombre = Opcional(provinciaNombre, 100, "nombre de provincia");
        DepartamentoCodigo = Opcional(departamentoCodigo, 20, "código de departamento");
        DepartamentoNombre = Opcional(departamentoNombre, 150, "nombre de departamento");
        MunicipioNombre = Opcional(municipioNombre, 150, "municipio");
        LocalidadNombre = Opcional(localidadNombre, 150, "localidad");
        ActualizadoEn = ahora;
    }

    /// <summary>
    /// RF07: borrado lógico. Los accesos NO se revocan: siguen indicando de quién era el lote,
    /// que es lo que necesitan el historial de ciclos y la auditoría.
    /// </summary>
    public void Desactivar(DateTimeOffset ahora)
    {
        ExigirActivo();
        EstaActivo = false;
        ActualizadoEn = ahora;
    }

    /// <summary>Acceso vigente de un usuario sobre este lote, o null si no tiene.</summary>
    public AccesoLote? AccesoDe(int usuarioId) => _accesos.FirstOrDefault(a => a.UsuarioId == usuarioId && a.EstaVigente);

    private void ExigirActivo()
    {
        if (!EstaActivo) throw new DomainRuleException("El lote fue eliminado y ya no se puede modificar.");
    }

    private static string ValidarNombre(string nombre)
    {
        var limpio = nombre?.Trim() ?? string.Empty;
        if (limpio.Length == 0) throw new DomainRuleException("El nombre del lote es obligatorio.");
        if (limpio.Length > LongitudMaximaNombre)
            throw new DomainRuleException($"El nombre del lote no puede superar los {LongitudMaximaNombre} caracteres.");
        return limpio;
    }

    private static decimal ValidarSuperficie(decimal hectareas)
    {
        if (hectareas <= 0) throw new DomainRuleException("La superficie del lote debe ser mayor que cero.");
        return decimal.Round(hectareas, 4);
    }

    private static string? Opcional(string? valor, int maximo, string campo)
    {
        var limpio = valor?.Trim();
        if (string.IsNullOrEmpty(limpio)) return null;
        if (limpio.Length > maximo) throw new DomainRuleException($"El {campo} no puede superar los {maximo} caracteres.");
        return limpio;
    }
}
