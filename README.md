# Sistema de Asistencia Agrícola (SAA) — Esqueleto (Fase 0)

Proyecto final de la Tecnicatura Universitaria en Desarrollo de Software.
Backend en **ASP.NET Core (.NET 10)** con Clean Architecture, base **PostgreSQL + PostGIS** y frontend **React + Vite + Tailwind**.

## Estructura

La organización de carpetas sigue las unidades de la cátedra (Backend 2026): Dominio y Aplicación (Unidad 3), Infraestructura (Unidad 4), Seguridad (Unidad 6) y Manejo de errores (Unidad 5).

```
SAA/
├── backend/
│   ├── SAA.slnx                         Solución (formato nuevo de .NET 10)
│   ├── src/
│   │   ├── SAA.Domain/                  Núcleo del negocio. No depende de nada (C# puro).
│   │   │   ├── Entities/                BaseEntity, TipoCultivo, Usuario, Rol, TokenUsuario
│   │   │   ├── ValueObjects/            ValueObject (base), Email, MarcoPlantacion
│   │   │   ├── Interfaces/              Puertos: I...Repositorio, IUnitOfWork
│   │   │   ├── Exceptions/              DomainException (abstracta), DomainRuleException, NotFoundException
│   │   │   ├── Enums/                   TipoRiego, ModalidadSiembra, TipoTokenUsuario, ResultadoInicioSesion
│   │   │   ├── Services/                Servicios de dominio: CalculadoraInsumos
│   │   │   ├── Policies/                Reglas parametrizadas: PoliticaAcceso, PoliticaContrasena
│   │   │   └── Constants/               NombresRol
│   │   ├── SAA.Application/             Casos de uso. Depende solo del Dominio.
│   │   │   ├── Features/
│   │   │   │   └── Insumos/Queries/SimularInsumos/   Query, Handler, Response
│   │   │   └── ApplicationServiceRegistration.cs   AddApplication()
│   │   ├── SAA.Infrastructure/          Implementa los puertos (EF Core + PostGIS).
│   │   │   ├── Persistence/             SaaDbContext, Configurations/, Migrations/
│   │   │   ├── Repositories/            TipoCultivoRepositorio
│   │   │   ├── Middleware/              GlobalExceptionHandler (ProblemDetails RFC 7807)
│   │   │   └── InfrastructureServiceExtensions.cs  AddInfrastructure()
│   │   └── SAA.Api/                     Presentación: Controllers/, Program.cs, Dockerfile
│   └── tests/
│       └── SAA.Domain.Tests/            Misma estructura que el Dominio: Entities/, ValueObjects/, Services/, Policies/
├── frontend/                            React + Vite + TypeScript + Tailwind + shadcn/ui + axios
├── docker-compose.yml                   PostgreSQL + PostGIS local
└── .env.example                         Copiar como .env
```

Regla de dependencias (la verifica el compilador):
`Api → Application → Domain` y `Infrastructure → Application, Domain`. El dominio no referencia a nadie.

### Errores de la API

| Excepción | HTTP | Cuándo |
| --- | --- | --- |
| `NotFoundException` | 404 | El recurso pedido no existe |
| `DomainRuleException` | 422 | Se viola una regla de negocio |
| Cualquier otra | 500 | Error inesperado (el detalle queda solo en el log) |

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
