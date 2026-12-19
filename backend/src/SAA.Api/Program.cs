using System.Text.Json.Serialization;
using SAA.Api.Extensions;
using SAA.Application;
using SAA.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ────── FASE 1: Registro de servicios ──────

// Controllers. Los enums viajan como texto ("Goteo", "SiembraDirecta") y no como números
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

// Cada capa registra sus propios servicios
builder.Services.AddApplication();                          // casos de uso
builder.Services.AddInfrastructure(builder.Configuration);  // EF Core, repositorios, manejo de errores

// CORS: solo el frontend autorizado (en producción, el dominio de Vercel)
var origenes = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins(origenes).AllowAnyHeader().AllowAnyMethod()));

// Fase 1: aquí se agregan AddAuthentication().AddJwtBearer(...) y AddAuthorization()

var app = builder.Build();

// Primer Super Administrador desde variables de entorno (solo si todavía no existe)
await app.InicializarSuperAdministradorAsync();

// ────── FASE 2: Pipeline de middlewares (el orden importa) ──────

app.UseExceptionHandler();   // PRIMERO: envuelve toda la cadena y responde con ProblemDetails

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();        // documento OpenAPI en /openapi/v1.json (solo en desarrollo)
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
// Fase 1: app.UseAuthentication(); va aquí, SIEMPRE antes de UseAuthorization()
app.UseAuthorization();
app.MapControllers();

app.Run();
