using System.Text.Json.Serialization;
using SAA.Api.BackgroundServices;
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
builder.Services.AddApplication();                          // MediatR, Validators, casos de uso
builder.Services.AddInfrastructure(builder.Configuration);  // EF Core, repositorios, BCrypt, JWT, errores

// Monitoreo climático en segundo plano cada 30 minutos (Fase 4, RNF06)
builder.Services.AddOptions<MonitoreoClimaticoOptions>().Bind(builder.Configuration.GetSection(MonitoreoClimaticoOptions.Seccion));
builder.Services.AddHostedService<MonitorClimaticoWorker>();

// Seguridad (Unidad 6): autenticación JWT Bearer + autorización por roles (RNF08, RNF09)
builder.Services.AddAutenticacionJwt();

// CORS: solo el frontend autorizado (en producción, el dominio de Vercel)
var origenes = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins(origenes).AllowAnyHeader().AllowAnyMethod()));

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
app.UseAuthentication();     // 1ro: ¿quién sos? (lee y valida el JWT)
app.UseAuthorization();      // 2do: ¿qué podés hacer? ([Authorize(Roles = ...)])
app.MapControllers();

app.Run();
