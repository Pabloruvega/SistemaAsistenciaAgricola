using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Tests.Fakes;

/// <summary>
/// Implementaciones en memoria de los puertos. Permiten probar los Handlers sin base de datos:
/// es la ventaja de que dependan de interfaces y no de EF Core (Unidad 3, punto 5.1).
/// </summary>
public sealed class BaseEnMemoria : IUnitOfWork
{
    public List<Usuario> Usuarios { get; } = [];
    public List<TokenUsuario> Tokens { get; } = [];
    public List<Rol> Roles { get; } = [];
    public List<RegistroAuditoria> Auditoria { get; } = [];
    public List<Lote> Lotes { get; } = [];
    public int Guardados { get; private set; }
    private int _siguienteId = 1;

    public BaseEnMemoria()
    {
        string[] nombres = [NombresRol.Productor, NombresRol.IngenieroAgronomo, NombresRol.Administrador, NombresRol.SuperAdministrador];
        for (var i = 0; i < nombres.Length; i++)
            Roles.Add(AsignarId(Rol.Crear(nombres[i], true), i + 1));
    }

    /// <summary>Simula lo que hace la base al insertar: asigna Id y carga el Rol.</summary>
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var u in Usuarios.Where(u => u.Id == 0))
            AsignarId(u, _siguienteId++);
        foreach (var u in Usuarios.Where(u => u.Rol is null))
            typeof(Usuario).GetProperty(nameof(Usuario.Rol))!.SetValue(u, Roles.First(r => r.Id == u.RolId));
        foreach (var t in Tokens.Where(t => t.UsuarioId == 0 && t.Usuario is not null))
            typeof(TokenUsuario).GetProperty(nameof(TokenUsuario.UsuarioId))!.SetValue(t, t.Usuario!.Id);
        foreach (var l in Lotes.Where(l => l.Id == 0))
        {
            AsignarId(l, _siguienteId++);
            foreach (var a in l.Accesos.Where(a => a.Id == 0))
            {
                AsignarId(a, _siguienteId++);
                typeof(AccesoLote).GetProperty(nameof(AccesoLote.LoteId))!.SetValue(a, l.Id);
            }
        }
        // Igual que SaaDbContext: los registros sobre entidades nuevas reciben el Id real
        foreach (var r in Auditoria.Where(r => r.EntidadPendiente is not null))
            r.ResolverEntidadPendiente();
        Guardados++;
        return Task.FromResult(1);
    }

    public Usuario AgregarUsuarioActivo(string email, string hash, string rol = NombresRol.Productor)
    {
        var rolEntidad = Roles.First(r => r.Nombre == rol);
        var u = Usuario.Crear("Usuario de Prueba", Email.Crear(email), hash, rolEntidad.Id, Reloj.Inicio);
        u.ConfirmarEmail();
        Usuarios.Add(u);
        SaveChangesAsync().Wait();
        return u;
    }

    private static T AsignarId<T>(T entidad, int id) where T : BaseEntity
    {
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(entidad, id);
        return entidad;
    }
}

public sealed class UsuarioRepositorioFake(BaseEnMemoria db) : IUsuarioRepositorio
{
    public Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(db.Usuarios.FirstOrDefault(u => u.Id == id));
    public Task<Usuario?> ObtenerPorEmailAsync(Email email, CancellationToken ct = default) =>
        Task.FromResult(db.Usuarios.FirstOrDefault(u => u.Email == email));
    public Task<bool> ExisteEmailAsync(Email email, CancellationToken ct = default) =>
        Task.FromResult(db.Usuarios.Any(u => u.Email == email));
    public Task<bool> ExisteConRolAsync(string nombreRol, CancellationToken ct = default) =>
        Task.FromResult(db.Usuarios.Any(u => db.Roles.First(r => r.Id == u.RolId).Nombre == nombreRol));
    public Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Usuario>>(db.Usuarios.OrderBy(u => u.NombreCompleto).ToList());
    public Task AgregarAsync(Usuario usuario, CancellationToken ct = default)
    {
        db.Usuarios.Add(usuario);
        return Task.CompletedTask;
    }
}

public sealed class RegistroAuditoriaRepositorioFake(BaseEnMemoria db) : IRegistroAuditoriaRepositorio
{
    public Task AgregarAsync(RegistroAuditoria registro, CancellationToken ct = default)
    {
        db.Auditoria.Add(registro);
        return Task.CompletedTask;
    }

    public Task<(IReadOnlyList<RegistroAuditoria> Registros, int Total)> ListarAsync(
        FiltroAuditoria filtro, int pagina, int tamanoPagina, CancellationToken ct = default)
    {
        var consulta = db.Auditoria.AsEnumerable();
        if (filtro.Accion is { } accion) consulta = consulta.Where(r => r.Accion == accion);
        if (filtro.UsuarioId is { } id) consulta = consulta.Where(r => r.UsuarioId == id);
        if (filtro.SoloSeguridad) consulta = consulta.Where(r => r.EsEventoDeSeguridad());
        var lista = consulta.OrderByDescending(r => r.Momento).ToList();
        // Simula el Include(r => r.Usuario) del repositorio real
        foreach (var r in lista.Where(r => r.UsuarioId is not null))
            typeof(RegistroAuditoria).GetProperty(nameof(RegistroAuditoria.Usuario))!
                .SetValue(r, db.Usuarios.FirstOrDefault(u => u.Id == r.UsuarioId));
        IReadOnlyList<RegistroAuditoria> pag = lista.Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina).ToList();
        return Task.FromResult((pag, lista.Count));
    }
}

public sealed class RolRepositorioFake(BaseEnMemoria db) : IRolRepositorio
{
    public Task<Rol?> ObtenerPorNombreAsync(string nombre, CancellationToken ct = default) =>
        Task.FromResult(db.Roles.FirstOrDefault(r => r.Nombre == nombre));
}

public sealed class TokenUsuarioRepositorioFake(BaseEnMemoria db) : ITokenUsuarioRepositorio
{
    public Task<TokenUsuario?> ObtenerPorHashAsync(string hashToken, TipoTokenUsuario tipo, CancellationToken ct = default) =>
        Task.FromResult(db.Tokens.FirstOrDefault(t => t.HashToken == hashToken && t.Tipo == tipo));
    public Task AgregarAsync(TokenUsuario token, CancellationToken ct = default)
    {
        db.Tokens.Add(token);
        return Task.CompletedTask;
    }
    public Task InvalidarPendientesAsync(int usuarioId, TipoTokenUsuario tipo, DateTimeOffset ahora, CancellationToken ct = default)
    {
        foreach (var t in db.Tokens.Where(t => t.UsuarioId == usuarioId && t.Tipo == tipo && !t.FueUsado))
            t.Invalidar(ahora);
        return Task.CompletedTask;
    }
}

/// <summary>"Hash" legible para los tests: no hace falta BCrypt real para probar la orquestación.</summary>
public sealed class HasherFake : IPasswordHasher
{
    public string Hash(string contrasena) => $"hash:{contrasena}";
    public bool Verificar(string contrasena, string hash) => hash == Hash(contrasena);
}

public sealed class TokenServiceFake : ITokenService
{
    public TokenAcceso GenerarToken(Usuario usuario, string nombreRol) =>
        new($"jwt-{usuario.Id}-{nombreRol}", Reloj.Inicio.AddHours(8));
}

public sealed class GeneradorTokenFake : IGeneradorTokenSeguro
{
    private int _contador;
    public TokenSeguro Generar()
    {
        var token = $"token-{++_contador}";
        return new TokenSeguro(token, CalcularHash(token));
    }
    public string CalcularHash(string token) => $"sha:{token}";
}

/// <summary>Reloj controlable: los tests pueden "adelantar el tiempo".</summary>
public sealed class Reloj : IReloj
{
    public static readonly DateTimeOffset Inicio = new(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);
    public DateTimeOffset AhoraUtc { get; private set; } = Inicio;
    public void Adelantar(TimeSpan tiempo) => AhoraUtc += tiempo;
}

/// <summary>Guarda los correos "enviados" para inspeccionarlos.</summary>
public sealed class EmailFake : IEmailService
{
    public List<(string Para, string Tipo, string Token)> Enviados { get; } = [];
    public Task EnviarActivacionCuentaAsync(Email destino, string nombre, string token, CancellationToken ct = default)
    {
        Enviados.Add((destino.Value, "activacion", token));
        return Task.CompletedTask;
    }
    public Task EnviarRecuperacionContrasenaAsync(Email destino, string nombre, string token, CancellationToken ct = default)
    {
        Enviados.Add((destino.Value, "recuperacion", token));
        return Task.CompletedTask;
    }
}


public sealed class LoteRepositorioFake(BaseEnMemoria db) : ILoteRepositorio
{
    public Task<Lote?> ObtenerActivoPorIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(db.Lotes.FirstOrDefault(l => l.Id == id && l.EstaActivo));

    public Task<IReadOnlyList<Lote>> ListarActivosDeUsuarioAsync(int usuarioId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Lote>>(db.Lotes
            .Where(l => l.EstaActivo && l.AccesoDe(usuarioId) is not null)
            .OrderBy(l => l.Nombre).ToList());

    public Task<IReadOnlyList<Lote>> ListarActivosAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Lote>>(db.Lotes.Where(l => l.EstaActivo).OrderBy(l => l.Nombre).ToList());

    public Task AgregarAsync(Lote lote, CancellationToken ct = default)
    {
        db.Lotes.Add(lote);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Sustituye a PostGIS en los tests: devuelve un valor fijo configurable y cuenta las llamadas,
/// para verificar que la superficie se recalcula solo cuando cambia el perímetro.
/// </summary>
public sealed class CalculadoraSuperficieFake : ICalculadoraSuperficie
{
    public decimal Hectareas { get; set; } = 12.3456m;
    public int Llamadas { get; private set; }

    public Task<decimal> CalcularHectareasAsync(Perimetro perimetro, CancellationToken ct = default)
    {
        Llamadas++;
        return Task.FromResult(Hectareas);
    }
}
