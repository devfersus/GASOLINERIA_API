using Almacen.Domain.Salidas;
using FluentAssertions;

namespace Almacen.UnitTests.Domain;

public sealed class SalidaTests
{
    [Fact]
    public void Anular_CuandoActiva_DebeAnular()
    {
        var s = Salida.Crear(1, 1, null, DateTime.UtcNow, 1);
        var r = s.Anular();
        r.IsSuccess.Should().BeTrue();
        s.Estado.Should().Be(EstadoSalida.ANULADA);
    }

    [Fact]
    public void Anular_CuandoYaAnulada_DebeRetornarError()
    {
        var s = Salida.Crear(1, 1, null, DateTime.UtcNow, 1);
        s.Anular();
        var r = s.Anular();
        r.IsFailure.Should().BeTrue();
    }
}
