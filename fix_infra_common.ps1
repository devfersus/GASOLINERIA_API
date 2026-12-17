$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
$IC = "$BASE\src\BuildingBlocks\Almacen.Infrastructure.Common\Almacen.Infrastructure.Common.csproj"

dotnet add $IC package Microsoft.AspNetCore.Http --version "2.2.2" 2>&1 | Out-Null
dotnet add $IC package Microsoft.Extensions.Http --version "8.0.1" 2>&1 | Out-Null
dotnet add $IC package Microsoft.AspNetCore.Hosting.Abstractions --version "2.2.0" 2>&1 | Out-Null

Write-Host "Building to verify..."
dotnet build "$BASE\Almacen.sln" -v q --no-restore 2>&1 | Select-Object -Last 10
