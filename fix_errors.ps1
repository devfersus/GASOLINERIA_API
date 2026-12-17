$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
$IC = "$BASE\src\BuildingBlocks\Almacen.Infrastructure.Common\Almacen.Infrastructure.Common.csproj"

# Add snake_case naming convention package
dotnet add $IC package EFCore.NamingConventions --version "8.0.3" 2>&1 | Out-Null
Write-Host "EFCore.NamingConventions added"

# Add ASP.NET Core packages for CurrentUser and AddHttpContextAccessor
dotnet add $IC package Microsoft.AspNetCore.Authentication --version "2.2.0" 2>&1 | Out-Null

Write-Host "Building..."
dotnet build "$BASE\Almacen.sln" -v q --no-restore 2>&1 | Where-Object { $_ -match 'error|Error|Compilac' }
