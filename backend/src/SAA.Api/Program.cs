using System.Text.Json.Serialization;
using SAA.Api.Errors;
using SAA.Application.Insumos;
using SAA.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ---------- Servicios ----------
// Los enums viajan como texto ("Goteo", "SiembraDirecta") y no como números
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

// Capa de Infraestructura (EF Core + PostGIS + repositorios)
builder.Services.AddInfrastructure(builder.Configuration);

// Casos de uso de la capa de Aplicación
builder.Services.AddScoped<SimularInsumosHandler>();

// Traduce DomainException a HTTP 400 con un mensaje claro (RNF15)
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

// CORS: solo el frontend autorizado (en producción, el dominio de Vercel)
var origenes = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins(origenes).AllowAnyHeader().AllowAnyMethod()));

// Fase 1: aquí se agregan AddAuthentication().AddJwtBearer(...) y AddAuthorization()

var app = builder.Build();

// ---------- Pipeline HTTP ----------
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // documento OpenAPI en /openapi/v1.json
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
