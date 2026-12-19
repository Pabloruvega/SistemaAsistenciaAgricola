# Sistema de Asistencia Agrícola (SAA) — Esqueleto (Fase 0)

Proyecto final de la Tecnicatura Universitaria en Desarrollo de Software.
Backend en **ASP.NET Core (.NET 10)** con Clean Architecture, base **PostgreSQL + PostGIS** y frontend **React + Vite + Tailwind**.

## Estructura

```
SAA/
├── backend/
│   ├── SAA.slnx                     Solución (formato nuevo de .NET 10)
│   ├── agregar-paquetes.ps1         Instala los paquetes NuGet (una sola vez)
│   ├── src/
│   │   ├── SAA.Domain/              Núcleo: entidades, reglas, puertos. No depende de nada.
│   │   │   ├── Common/              Entity, DomainException
│   │   │   └── Cultivos/            TipoCultivo, MarcoPlantacion, CalculadoraInsumos, ITipoCultivoRepository
│   │   ├── SAA.Application/         Casos de uso. Depende solo del dominio.
│   │   │   └── Insumos/             SimularInsumosHandler
│   │   ├── SAA.Infrastructure/      EF Core, PostGIS, repositorios (adaptadores).
│   │   │   ├── Persistence/         SaaDbContext + configuraciones de tablas
│   │   │   └── Repositories/        TipoCultivoRepository
│   │   └── SAA.Api/                 Presentación: controllers, Program.cs, Dockerfile
│   └── tests/
│       └── SAA.Domain.Tests/        Tests de la calculadora de insumos (xUnit)
├── frontend/                        React + Vite + TypeScript + Tailwind + axios
├── docker-compose.yml               PostgreSQL + PostGIS local
└── .env.example                     Copiar como .env
```

Regla de dependencias (la verifica el compilador):
`Api → Application → Domain` y `Infrastructure → Application, Domain`. El dominio no referencia a nadie.

## Requisitos en Windows

| Herramienta | Verificación en PowerShell |
| --- | --- |
| Git for Windows | `git --version` |
| .NET 10 SDK | `dotnet --version` |
| Node.js LTS | `node -v` |
| Docker Desktop (con WSL 2) | `docker compose version` |

Docker Desktop necesita la virtualización activada en la BIOS y WSL 2 (`wsl --install` en PowerShell como administrador).

## Puesta en marcha (PowerShell)

### 1. Base de datos

```powershell
cd SAA
Copy-Item .env.example .env      # editar .env y poner una contraseña
docker compose up -d
docker compose ps                # saa-db debe figurar como "healthy"
```

### 2. Backend

```powershell
cd backend
.\agregar-paquetes.ps1           # solo la primera vez
# Si PowerShell bloquea el script:
#   Set-ExecutionPolicy -Scope CurrentUser RemoteSigned

# Cadena de conexión como secreto local (RNF25: no va en el código ni en Git).
# Usá la misma contraseña que pusiste en .env
dotnet user-secrets --project src/SAA.Api set "ConnectionStrings:Default" "Host=localhost;Port=55432;Database=saa;Username=saa;Password=TU_CONTRASEÑA"
```

#### Primera migración

```powershell
dotnet ef migrations add Inicial --project src/SAA.Infrastructure --startup-project src/SAA.Api --output-dir Persistence/Migrations
dotnet ef database update --project src/SAA.Infrastructure --startup-project src/SAA.Api
```

Esto crea la extensión PostGIS, la tabla `tipo_cultivo` y un "Cultivo de ejemplo" con valores **ilustrativos**.

#### Ejecutar

```powershell
dotnet test                                  # tests de la calculadora
dotnet run --project src/SAA.Api             # API en http://localhost:5071
```

Para probar los endpoints, abrí `src/SAA.Api/SAA.Api.http` en Visual Studio o VS Code (extensión REST Client).

### 3. Frontend

```powershell
cd ..\frontend
Copy-Item .env.example .env
npm install
npm run dev                                  # http://localhost:5173
```

La pantalla debe mostrar **API OK** y **Base de datos: Conectada**.

### Opcional: shadcn/ui

```powershell
cd frontend
npx shadcn@latest init
```

El alias `@/` ya está configurado en `vite.config.ts` y en los `tsconfig`.

## Endpoints de la fase 0

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/health` | Estado de la API y de la conexión a la base |
| POST | `/api/simulador` | Calcula insumos de un escenario sin guardar (adelanto de RF11) |
| GET | `/openapi/v1.json` | Documento OpenAPI (solo en desarrollo) |

## Fórmula de insumos (dominio)

La distancia entre surcos (D) se mide de centro a centro y delimita el ancho del bordo.

- Metros de bordo por ha = 10 000 / D(m)
- Plantas por ha = metros de bordo/ha × hileras por bordo / distancia entre plantas(m)
- Cinta (goteo) = metros de bordo/ha × líneas de cinta por bordo × ha
- Surco = metros de bordo/ha × ha
- Kg de semilla (siembra directa) = plantas / (poder germinativo / 100) × peso de mil semillas(g) / 1 000 000

No descuenta cabeceras ni caminos internos.
