$AT = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API\tests\Almacen.ArchitectureTests\Almacen.ArchitectureTests.csproj'
dotnet add $AT package FluentAssertions --version '6.12.1' 2>&1 | Out-Null
Write-Host "FluentAssertions added to ArchTests"
