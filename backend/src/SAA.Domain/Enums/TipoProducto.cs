namespace SAA.Domain.Enums;

/// <summary>RF14: tipo de producto del catálogo. En PostgreSQL es el enum nativo product_type.</summary>
public enum TipoProducto
{
    Fertilizante,
    Herbicida,
    Fungicida,
    Insecticida,
    Otro
}
