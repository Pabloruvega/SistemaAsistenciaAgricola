using Microsoft.AspNetCore.Mvc;
using SAA.Infrastructure.Persistence;

namespace SAA.Api.Controllers;

/// <summary>
/// Fase 0: confirma que la API está viva y que llega a la base de datos.
/// El frontend lo consume para mostrar "API OK".
/// </summary>
[ApiController]
[Route("api/health")]
public class HealthController(SaaDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        bool baseDeDatos;
        try { baseDeDatos = await db.Database.CanConnectAsync(ct); }
        catch { baseDeDatos = false; }

        return Ok(new { estado = "ok", baseDeDatos, hora = DateTimeOffset.UtcNow });
    }
}
