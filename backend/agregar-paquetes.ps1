# Ejecutar desde la carpeta backend, en PowerShell:
#   .\agregar-paquetes.ps1
# Si Windows bloquea el script:  Set-ExecutionPolicy -Scope CurrentUser RemoteSigned
#
# Las versiones de los paquetes ya estan fijadas en los .csproj a la serie 10.0.x,
# compatible con .NET 10. La serie 11.x requiere .NET 11 y NO sirve para este proyecto.

Write-Host "Herramienta dotnet-ef en la serie 10 (la 11 requiere .NET 11)" -ForegroundColor Cyan
dotnet tool update --global dotnet-ef --version 10.0.7 --allow-downgrade

Write-Host "Restaurando paquetes y compilando..." -ForegroundColor Cyan
dotnet restore
dotnet build --no-restore

Write-Host "Version de dotnet-ef instalada:" -ForegroundColor Cyan
dotnet ef --version
