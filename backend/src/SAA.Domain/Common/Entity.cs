namespace SAA.Domain.Common;

/// <summary>
/// Clase base de todas las entidades del dominio.
/// El identificador lo asigna la base de datos (PK autoincremental).
/// </summary>
public abstract class Entity
{
    public int Id { get; protected set; }
}
