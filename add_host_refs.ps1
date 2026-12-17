$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
$HAPI = "$BASE\src\Host\Almacen.Api\Almacen.Api.csproj"

$refs = @(
    "$BASE\src\Modules\Combustible\Combustible.Api\Combustible.Api.csproj",
    "$BASE\src\Modules\Combustible\Combustible.Infrastructure\Combustible.Infrastructure.csproj",
    "$BASE\src\Modules\Maquinaria\Maquinaria.Api\Maquinaria.Api.csproj",
    "$BASE\src\Modules\Maquinaria\Maquinaria.Infrastructure\Maquinaria.Infrastructure.csproj",
    "$BASE\src\Modules\Compras\Compras.Api\Compras.Api.csproj",
    "$BASE\src\Modules\Compras\Compras.Infrastructure\Compras.Infrastructure.csproj",
    "$BASE\src\Modules\Almacen\Almacen.Api\Almacen.Api.csproj",
    "$BASE\src\Modules\Almacen\Almacen.Infrastructure\Almacen.Infrastructure.csproj",
    "$BASE\src\Modules\Inventario\Inventario.Api\Inventario.Api.csproj",
    "$BASE\src\Modules\Inventario\Inventario.Infrastructure\Inventario.Infrastructure.csproj",
    "$BASE\src\Modules\Personas\Personas.Api\Personas.Api.csproj",
    "$BASE\src\Modules\Personas\Personas.Infrastructure\Personas.Infrastructure.csproj"
)

foreach ($r in $refs) {
    dotnet add $HAPI reference $r 2>&1 | Out-Null
    Write-Host "  -> referenced $(Split-Path $r -Leaf)"
}

# Also add Inventario.Application reference to Almacen.Application
# (TransicionarSolicitudUseCase uses IStockService)
$AALM_APP = "$BASE\src\Modules\Almacen\Almacen.Application\Almacen.Application.csproj"
$INV_APP  = "$BASE\src\Modules\Inventario\Inventario.Application\Inventario.Application.csproj"
dotnet add $AALM_APP reference $INV_APP 2>&1 | Out-Null
Write-Host "  -> Almacen.Application -> Inventario.Application"

# Compras.Application needs Inventario.Application
$CMP_APP = "$BASE\src\Modules\Compras\Compras.Application\Compras.Application.csproj"
dotnet add $CMP_APP reference $INV_APP 2>&1 | Out-Null
Write-Host "  -> Compras.Application -> Inventario.Application"

# Maquinaria.Application needs Inventario.Application
$MAQ_APP = "$BASE\src\Modules\Maquinaria\Maquinaria.Application\Maquinaria.Application.csproj"
dotnet add $MAQ_APP reference $INV_APP 2>&1 | Out-Null
Write-Host "  -> Maquinaria.Application -> Inventario.Application"

# Combustible.Application needs Inventario.Application
$CMB_APP = "$BASE\src\Modules\Combustible\Combustible.Application\Combustible.Application.csproj"
dotnet add $CMB_APP reference $INV_APP 2>&1 | Out-Null
Write-Host "  -> Combustible.Application -> Inventario.Application"

# Inventario.Infrastructure and Almacen.Infrastructure need Inventario.Application
$INV_INF = "$BASE\src\Modules\Inventario\Inventario.Infrastructure\Inventario.Infrastructure.csproj"
dotnet add $INV_INF reference $INV_APP 2>&1 | Out-Null
Write-Host "  -> Inventario.Infrastructure -> Inventario.Application"

$AALM_INF = "$BASE\src\Modules\Almacen\Almacen.Infrastructure\Almacen.Infrastructure.csproj"
dotnet add $AALM_INF reference $INV_APP 2>&1 | Out-Null
Write-Host "  -> Almacen.Infrastructure -> Inventario.Application"

$CMP_INF = "$BASE\src\Modules\Compras\Compras.Infrastructure\Compras.Infrastructure.csproj"
dotnet add $CMP_INF reference $INV_APP 2>&1 | Out-Null
Write-Host "  -> Compras.Infrastructure -> Inventario.Application"

$MAQ_INF = "$BASE\src\Modules\Maquinaria\Maquinaria.Infrastructure\Maquinaria.Infrastructure.csproj"
dotnet add $MAQ_INF reference $INV_APP 2>&1 | Out-Null
Write-Host "  -> Maquinaria.Infrastructure -> Inventario.Application"

$CMB_INF = "$BASE\src\Modules\Combustible\Combustible.Infrastructure\Combustible.Infrastructure.csproj"
dotnet add $CMB_INF reference $INV_APP 2>&1 | Out-Null
Write-Host "  -> Combustible.Infrastructure -> Inventario.Application"

Write-Host "All cross-module references added"
