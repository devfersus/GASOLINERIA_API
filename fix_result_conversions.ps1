$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API\src'

# Fix: Result<decimal> -> Result implicit conversion
# Pattern: `if (r.IsFailure) return r;` where r is Result<decimal>
$files = @(
    'Modules\Almacen\Almacen.Application\Salidas\RegistrarSalidaUseCase.cs',
    'Modules\Almacen\Almacen.Application\Salidas\AnularSalidaUseCase.cs',
    'Modules\Almacen\Almacen.Application\Solicitudes\TransicionarSolicitudUseCase.cs',
    'Modules\Compras\Compras.Application\Requerimientos\RegistrarCompraUseCase.cs',
    'Modules\Maquinaria\Maquinaria.Application\Mantenimientos\RegistrarMantenimientoUseCase.cs',
    'Modules\Combustible\Combustible.Application\Abastecimientos\RegistrarAbastecimientoUseCase.cs'
)

foreach ($f in $files) {
    $full = "$BASE\$f"
    if (Test-Path $full) {
        $content = Get-Content $full -Raw
        # Replace patterns: return r; / return sr; / return ri; (typed results)
        $content = $content -replace 'if \(r\.IsFailure\) return r;', 'if (r.IsFailure) return Result.Fail(r.Error!);'
        $content = $content -replace 'if \(sr\.IsFailure\) return sr;', 'if (sr.IsFailure) return Result.Fail(sr.Error!);'
        $content = $content -replace 'if \(ri\.IsFailure\) return ri;', 'if (ri.IsFailure) return Result.Fail(ri.Error!);'
        Set-Content -Path $full -Value $content -Encoding UTF8
        Write-Host "  -> fixed $(Split-Path $full -Leaf)"
    }
}
Write-Host "Result conversion fixes done"
