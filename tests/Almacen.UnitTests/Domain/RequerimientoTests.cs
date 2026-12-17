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
