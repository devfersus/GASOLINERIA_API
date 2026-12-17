$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
function W($rel, $content) {
    $full = "$BASE\$rel"
    $dir  = Split-Path $full
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    Set-Content -Path $full -Value $content -Encoding UTF8
    Write-Host "  -> $(Split-Path $full -Leaf)"
}

# ─── UNIT TESTS ───────────────────────────────────────────────────────────────
# Add references to UnitTests project
$UT = "$BASE\tests\Almacen.UnitTests\Almacen.UnitTests.csproj"
dotnet add $UT package xunit --version '2.9.3' 2>&1 | Out-Null
dotnet add $UT package xunit.runner.visualstudio --version '2.8.2' 2>&1 | Out-Null
dotnet add $UT package FluentAssertions --version '6.12.1' 2>&1 | Out-Null
dotnet add $UT reference "$BASE\src\Modules\Almacen\Almacen.Domain\Almacen.Domain.csproj" 2>&1 | Out-Null
dotnet add $UT reference "$BASE\src\Modules\Inventario\Inventario.Domain\Inventario.Domain.csproj" 2>&1 | Out-Null
dotnet add $UT reference "$BASE\src\Modules\Compras\Compras.Domain\Compras.Domain.csproj" 2>&1 | Out-Null
Write-Host "  -> UnitTests packages added"

W 'tests\Almacen.UnitTests\Domain\SolicitudStateMachineTests.cs' @'
using Almacen.Domain.Solicitudes;
using FluentAssertions;

namespace Almacen.UnitTests.Domain;

public sealed class SolicitudStateMachineTests
{
    private static Solicitud CrearSolicitud() =>
        Solicitud.Crear(1, 1, null, DateTime.UtcNow);

    [Fact]
    public void Aceptar_CuandoPendiente_DebeTransicionarAceptado()
    {
        var s = CrearSolicitud();
        var r = s.Aceptar(1, DateTime.UtcNow);
        r.IsSuccess.Should().BeTrue();
        s.Estado.Should().Be(EstadoSolicitud.ACEPTADO);
    }

    [Fact]
    public void Aprobar_CuandoAceptado_DebeTransicionarAprobado()
    {
        var s = CrearSolicitud();
        s.Aceptar(1, DateTime.UtcNow);
        var r = s.Aprobar(1, DateTime.UtcNow);
        r.IsSuccess.Should().BeTrue();
        s.Estado.Should().Be(EstadoSolicitud.APROBADO);
    }

    [Fact]
    public void Aprobar_CuandoPendiente_DebeRetornarError()
    {
        var s = CrearSolicitud();
        var r = s.Aprobar(1, DateTime.UtcNow);
        r.IsFailure.Should().BeTrue();
        r.Error!.Code.Should().Be("Almacen.TransicionInvalida");
    }

    [Fact]
    public void Entregar_CuandoAprobado_DebeTransicionarEntregado()
    {
        var s = CrearSolicitud();
        s.Aceptar(1, DateTime.UtcNow);
        s.Aprobar(1, DateTime.UtcNow);
        var r = s.Entregar(1, DateTime.UtcNow);
        r.IsSuccess.Should().BeTrue();
        s.Estado.Should().Be(EstadoSolicitud.ENTREGADO);
    }

    [Fact]
    public void Rechazar_CuandoEntregado_DebeRetornarError()
    {
        var s = CrearSolicitud();
        s.Aceptar(1, DateTime.UtcNow);
        s.Aprobar(1, DateTime.UtcNow);
        s.Entregar(1, DateTime.UtcNow);
        var r = s.Rechazar(1, DateTime.UtcNow);
        r.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Historial_DespuesDeTransiciones_DebeRegistrarCambios()
    {
        var s = CrearSolicitud();
        s.Aceptar(1, DateTime.UtcNow);
        s.Aprobar(2, DateTime.UtcNow);
        s.Historial.Should().HaveCount(3); // PENDIENTE + ACEPTADO + APROBADO
    }
}
'@

W 'tests\Almacen.UnitTests\Domain\SalidaTests.cs' @'
using Almacen.Domain.Salidas;
using FluentAssertions;

namespace Almacen.UnitTests.Domain;

public sealed class SalidaTests
{
    [Fact]
    public void Anular_CuandoActiva_DebeAnular()
    {
        var s = Salida.Crear(1, 1, null, null, DateTime.UtcNow, 1);
        var r = s.Anular();
        r.IsSuccess.Should().BeTrue();
        s.Estado.Should().Be(EstadoSalida.ANULADA);
    }

    [Fact]
    public void Anular_CuandoYaAnulada_DebeRetornarError()
    {
        var s = Salida.Crear(1, 1, null, null, DateTime.UtcNow, 1);
        s.Anular();
        var r = s.Anular();
        r.IsFailure.Should().BeTrue();
    }
}
'@

W 'tests\Almacen.UnitTests\Domain\RequerimientoTests.cs' @'
using Compras.Domain.Entities;
using FluentAssertions;

namespace Almacen.UnitTests.Domain;

public sealed class RequerimientoTests
{
    [Fact]
    public void Aprobar_CuandoPendiente_DebeTransicionarAprobado()
    {
        var r = RequerimientoCompra.Crear(1, null, DateTime.UtcNow);
        var res = r.Aprobar(1);
        res.IsSuccess.Should().BeTrue();
        r.Estado.Should().Be(EstadoRequerimiento.APROBADO);
    }

    [Fact]
    public void Anular_CuandoYaAnulado_DebeRetornarError()
    {
        var r = RequerimientoCompra.Crear(1, null, DateTime.UtcNow);
        r.Anular();
        var res = r.Anular();
        res.IsFailure.Should().BeTrue();
    }
}
'@

# ─── ARCHITECTURE TESTS ───────────────────────────────────────────────────────
$AT = "$BASE\tests\Almacen.ArchitectureTests\Almacen.ArchitectureTests.csproj"
dotnet add $AT package NetArchTest.Rules --version '1.3.2' 2>&1 | Out-Null
dotnet add $AT package xunit --version '2.9.3' 2>&1 | Out-Null
dotnet add $AT package xunit.runner.visualstudio --version '2.8.2' 2>&1 | Out-Null
dotnet add $AT reference "$BASE\src\Modules\Almacen\Almacen.Domain\Almacen.Domain.csproj" 2>&1 | Out-Null
dotnet add $AT reference "$BASE\src\Modules\Almacen\Almacen.Application\Almacen.Application.csproj" 2>&1 | Out-Null
Write-Host "  -> ArchTests packages added"

W 'tests\Almacen.ArchitectureTests\ArchitectureTests.cs' @'
using FluentAssertions;
using NetArchTest.Rules;

namespace Almacen.ArchitectureTests;

/// <summary>
/// Verifica que el dominio no dependa de capas de infraestructura.
/// </summary>
public sealed class ArchitectureTests
{
    private const string DomainNs = "Almacen.Domain";
    private const string ApplicationNs = "Almacen.Application";
    private const string InfrastructureNs = "Almacen.Infrastructure";

    [Fact]
    public void Domain_NoDependeDeInfrastructure()
    {
        var result = Types.InAssembly(typeof(Almacen.Domain.Solicitudes.Solicitud).Assembly)
            .ShouldNot().HaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "El dominio no debe depender de EF Core");
    }

    [Fact]
    public void Domain_NoDependeDeApplication()
    {
        var result = Types.InAssembly(typeof(Almacen.Domain.Solicitudes.Solicitud).Assembly)
            .ShouldNot().HaveDependencyOn("Almacen.Application")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "El dominio no debe depender de la capa Application");
    }
}
'@

# ─── HTTP test files ──────────────────────────────────────────────────────────
W 'tests\http\auth.http' @'
@base = http://localhost:5000/api/v1

### Login
POST {{base}}/auth/login
Content-Type: application/json

{
  "alias": "admin",
  "password": "admin123"
}

### Obtener usuario actual
# @name login
GET {{base}}/auth/me
Authorization: Bearer {{login.response.body.token}}
'@

W 'tests\http\inventario.http' @'
@base = http://localhost:5000/api/v1
@token = TU_TOKEN_AQUI

### Listar stock
GET {{base}}/inventario/stock?page=1&pageSize=20
Authorization: Bearer {{token}}

### Registrar entrada
POST {{base}}/inventario/entradas
Content-Type: application/json
Authorization: Bearer {{token}}

{
  "productoId": 1,
  "cantidad": 10,
  "costoUnitario": 15.50,
  "numeroGuia": "GR-001",
  "observacion": "Entrada de prueba",
  "usuarioId": 1
}
'@

W 'tests\http\solicitudes.http' @'
@base = http://localhost:5000/api/v1
@token = TU_TOKEN_AQUI

### Crear solicitud
POST {{base}}/solicitudes
Content-Type: application/json
Authorization: Bearer {{token}}

{
  "carpetaId": 1,
  "trabajadorId": 1,
  "observacion": "Solicitud de prueba",
  "detalles": [
    { "productoId": 1, "cantidad": 2, "observacion": null }
  ]
}

### Listar solicitudes
GET {{base}}/solicitudes?page=1&pageSize=20&estado=PENDIENTE
Authorization: Bearer {{token}}

### Aceptar solicitud
POST {{base}}/solicitudes/1/transicion
Content-Type: application/json
Authorization: Bearer {{token}}

{
  "accion": "Aceptar"
}
'@

Write-Host "Tests and HTTP files done"
