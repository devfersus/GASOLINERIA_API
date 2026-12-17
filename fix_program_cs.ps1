$f = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API\src\Host\Almacen.Api\Program.cs'
$content = Get-Content $f -Raw
# Fix 1: remove Configuration arg from AddSeguridadModule
$content = $content -replace 'AddSeguridadModule\(builder\.Configuration\)', 'AddSeguridadModule()'
# Fix 2: replace AddNpgsql with AddNpgSql (correct casing for health checks package)
$content = $content -replace '\.AddNpgsql\(', '.AddNpgSql('
Set-Content -Path $f -Value $content -Encoding UTF8
Write-Host "Program.cs fixed"
