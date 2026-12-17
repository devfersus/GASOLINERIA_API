$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
$SINF = "$BASE\src\Modules\Seguridad\Seguridad.Infrastructure\Seguridad.Infrastructure.csproj"

dotnet add $SINF package Microsoft.AspNetCore.Identity --version "8.0.11" 2>&1 | Out-Null
dotnet add $SINF package Microsoft.IdentityModel.Tokens --version "8.3.4" 2>&1 | Out-Null
dotnet add $SINF package System.IdentityModel.Tokens.Jwt --version "8.3.4" 2>&1 | Out-Null
Write-Host "JWT packages added to Seguridad.Infrastructure"

# Add to Host too
$HAPI = "$BASE\src\Host\Almacen.Api\Almacen.Api.csproj"
dotnet add $HAPI package Microsoft.AspNetCore.Authentication.JwtBearer --version "8.0.11" 2>&1 | Out-Null
dotnet add $HAPI package Swashbuckle.AspNetCore --version "6.9.0" 2>&1 | Out-Null
dotnet add $HAPI package Serilog.AspNetCore --version "8.0.3" 2>&1 | Out-Null
dotnet add $HAPI package Serilog.Sinks.Console --version "6.0.0" 2>&1 | Out-Null
dotnet add $HAPI package FluentValidation.AspNetCore --version "11.3.0" 2>&1 | Out-Null
dotnet add $HAPI package Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore --version "8.0.11" 2>&1 | Out-Null
dotnet add $HAPI package ClosedXML --version "0.104.2" 2>&1 | Out-Null
Write-Host "Host packages added"

# Build check
Write-Host "Building..."
dotnet build "$BASE\Almacen.sln" -v q --no-restore 2>&1 | Select-Object -Last 5
