using Almacen.Domain.Solicitudes;
using FluentAssertions;

namespace Almacen.UnitTests.Domain;

public sealed class SolicitudStateMachineTests
{
    private static Solicitud CrearSolicitud() =>
        Solicitud.Crear(1, 1, "Test", null, DateTime.UtcNow);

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
