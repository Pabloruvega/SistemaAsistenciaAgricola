namespace SAA.Domain.Entities;

/// <summary>
/// Clase base de todas las entidades: aporta la identidad (Id).
/// El Id es int autoincremental porque así está definido el modelo de datos del TFT
/// (columnas id_* con IDENTITY en PostgreSQL); lo asigna la base de datos al insertar.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; protected set; }
}
