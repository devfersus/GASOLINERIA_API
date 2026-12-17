$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
$HAPI = "$BASE\src\Host\Almacen.Api\Almacen.Api.csproj"
dotnet add $HAPI package AspNetCore.HealthChecks.NpgSql --version '8.0.2' 2>&1 | Out-Null
Write-Host "AspNetCore.HealthChecks.NpgSql added"
