namespace SAA.Domain.Cultivos;

/// <summary>Modalidad de implantación del cultivo (RF09).</summary>
public enum ModalidadSiembra
{
    SiembraDirecta = 1,
    Trasplante = 2
}

/// <summary>Tipos de riego soportados en esta versión (RF09): goteo y surco.</summary>
public enum TipoRiego
{
    Goteo = 1,
    Surco = 2
}
