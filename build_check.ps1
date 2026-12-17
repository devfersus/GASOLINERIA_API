$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
Write-Host "=== RESTORE ==="
dotnet restore "$BASE\Almacen.sln" -v q 2>&1 | Select-Object -Last 3
Write-Host "`n=== BUILD ==="
$output = dotnet build "$BASE\Almacen.sln" -v q --no-restore 2>&1
$errors   = $output | Where-Object { $_ -match '\berror\b' }
$summary  = $output | Select-Object -Last 5
Write-Host "--- Errores ---"
$errors | Select-Object -First 60 | ForEach-Object { Write-Host $_ }
Write-Host "--- Ultimas lineas ---"
$summary | ForEach-Object { Write-Host $_ }
Write-Host "Total errores: $($errors.Count)"
