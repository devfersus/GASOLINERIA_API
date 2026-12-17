$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
$HAPI = "$BASE\src\Host\Almacen.Api\Almacen.Api.csproj"

# Add missing module references to Host
$missing = @(
    "$BASE\src\Modules\Seguridad\Seguridad.Api\Seguridad.Api.csproj",
    "$BASE\src\Modules\Seguridad\Seguridad.Infrastructure\Seguridad.Infrastructure.csproj",
    "$BASE\src\Modules\Catalogo\Catalogo.Api\Catalogo.Api.csproj",
    "$BASE\src\Modules\Catalogo\Catalogo.Infrastructure\Catalogo.Infrastructure.csproj",
    "$BASE\src\Modules\Almacen\Almacen.Api\Almacen.Endpoints.csproj"
)
foreach ($r in $missing) {
    dotnet add $HAPI reference $r 2>&1 | Out-Null
    Write-Host "  -> referenced $(Split-Path $r -Leaf)"
}

# Add FrameworkReference to Almacen.Endpoints.csproj
$ep = "$BASE\src\Modules\Almacen\Almacen.Api\Almacen.Endpoints.csproj"
$xml = Get-Content $ep -Raw
if ($xml -notmatch 'Microsoft.AspNetCore.App') {
    $xml = $xml -replace '</Project>', '  <ItemGroup><FrameworkReference Include="Microsoft.AspNetCore.App" /></ItemGroup>'+"`n</Project>"
    Set-Content -Path $ep -Value $xml -Encoding UTF8
    Write-Host "  -> FrameworkRef added to Almacen.Endpoints.csproj"
}

Write-Host "Done"
