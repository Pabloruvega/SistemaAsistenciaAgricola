# Ejecutar UNA sola vez desde la carpeta backend, en PowerShell:
#   .\agregar-paquetes.ps1
# Si Windows bloquea el script:  Set-ExecutionPolicy -Scope CurrentUser RemoteSigned
#
# Sin número de versión, dotnet instala la última versión estable de cada paquete.
# Verificá en nuget.org que sea compatible con .NET 10.

$ErrorActionPreference = "Stop"

Write-Host "Infraestructura: EF Core + PostgreSQL + PostGIS" -ForegroundColor Cyan
dotnet add src/SAA.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add src/SAA.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite

Write-Host "API: herramientas de diseño para migraciones" -ForegroundColor Cyan
dotnet add src/SAA.Api package Microsoft.EntityFrameworkCore.Design

Write-Host "Herramienta global dotnet-ef (migraciones)" -ForegroundColor Cyan
dotnet tool install --global dotnet-ef

Write-Host "Restaurando y compilando..." -ForegroundColor Cyan
dotnet build

Write-Host "Listo. Siguiente paso: ver README, seccion 'Primera migracion'." -ForegroundColor Green
