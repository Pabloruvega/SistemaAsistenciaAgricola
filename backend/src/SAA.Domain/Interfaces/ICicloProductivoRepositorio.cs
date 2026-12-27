using SAA.Domain.Entities;

namespace SAA.Domain.Interfaces;

/// <summary>Puerto de persistencia de ciclos productivos. Siempre devuelve el ciclo con su Configuracion.</summary>
public interface ICicloProductivoRepositorio
{
    /// <summary>Ciclo activo (Planificado o EnCurso) del lote, o null si no tiene.</summary>
    Task<CicloProductivo?> ObtenerActivoDeLoteAsync(int loteId, CancellationToken ct = default);

    /// <summary>Ciclos en curso (ya sembrados) de lotes activos: los que revisa el monitoreo climático (RNF06).</summary>
    Task<IReadOnlyList<CicloProductivo>> ListarEnCursoAsync(CancellationToken ct = default);

    Task AgregarAsync(CicloProductivo ciclo, CancellationToken ct = default);
}
