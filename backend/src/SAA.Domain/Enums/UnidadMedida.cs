namespace SAA.Domain.Enums;

/// <summary>
/// RF15: unidad de la dosis aplicada, "lts/ha o kg/ha" según el TFT. En PostgreSQL es el enum nativo measurement_unit.
/// Si más adelante hicieran falta otras (cc/ha, g/ha), se agregan al final: PostgreSQL permite sumar valores, no quitarlos.
/// </summary>
public enum UnidadMedida
{
    LitrosPorHectarea,
    KilosPorHectarea
}
