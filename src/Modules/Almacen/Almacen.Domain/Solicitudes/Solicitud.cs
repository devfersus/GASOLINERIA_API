using Almacen.SharedKernel;

namespace Almacen.Domain.Solicitudes;

public sealed class Solicitud : AggregateRoot<int>
{
    private readonly List<SolicitudDetalle>   _detalles   = new();
    private readonly List<SolicitudHistorial> _historial  = new();

    public int    CarpetaId       { get; private set; }
    public int    TrabajadorId    { get; private set; }
    public EstadoSolicitud Estado { get; private set; }
    public string  Motivo         { get; private set; } = "";
    public string? Observacion    { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaLimite   { get; private set; }
    public bool   EsDevolutivo    { get; private set; }
    public int?   SalidaId        { get; private set; }

    public IReadOnlyList<SolicitudDetalle>   Detalles  => _detalles.AsReadOnly();
    public IReadOnlyList<SolicitudHistorial> Historial => _historial.AsReadOnly();

    private Solicitud() { }

    public static Solicitud Crear(int carpetaId, int trabajadorId, string? motivo,
        string? obs, DateTime ahora, bool esDevolutivo = false)
    {
        Guard.Positive(carpetaId,    nameof(carpetaId));
        Guard.Positive(trabajadorId, nameof(trabajadorId));
        var s = new Solicitud
        {
            CarpetaId     = carpetaId,
            TrabajadorId  = trabajadorId,
            Estado        = EstadoSolicitud.PENDIENTE,
            Motivo        = motivo ?? "Solicitud de materiales",
            Observacion   = obs,
            FechaCreacion = ahora,
            FechaLimite   = ahora.AddDays(7),
            EsDevolutivo  = esDevolutivo
        };
        s._historial.Add(SolicitudHistorial.Crear(0, EstadoSolicitud.PENDIENTE, null, ahora));
        return s;
    }

    public Result Aceptar(int usuarioId, DateTime ahora)
    {
        if (Estado != EstadoSolicitud.PENDIENTE)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.ACEPTADO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.ACEPTADO, usuarioId, ahora));
        return Result.Ok();
    }

    public Result Aprobar(int usuarioId, DateTime ahora)
    {
        if (Estado != EstadoSolicitud.ACEPTADO)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.APROBADO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.APROBADO, usuarioId, ahora));
        return Result.Ok();
    }

    public Result Entregar(int usuarioId, DateTime ahora)
    {
        if (Estado != EstadoSolicitud.APROBADO)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.ENTREGADO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.ENTREGADO, usuarioId, ahora));
        return Result.Ok();
    }

    public Result Devolver(int usuarioId, DateTime ahora)
    {
        if (Estado != EstadoSolicitud.ENTREGADO)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.DEVUELTO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.DEVUELTO, usuarioId, ahora));
        return Result.Ok();
    }

    public Result Rechazar(int usuarioId, DateTime ahora)
    {
        if (Estado is EstadoSolicitud.ENTREGADO or EstadoSolicitud.DEVUELTO or EstadoSolicitud.RECHAZADO)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.RECHAZADO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.RECHAZADO, usuarioId, ahora));
        return Result.Ok();
    }

    public void AgregarDetalle(int productoId, decimal cantidad)
    {
        Guard.Positive(productoId, nameof(productoId));
        Guard.Positive(cantidad, nameof(cantidad));
        short linea = (short)(_detalles.Count + 1);
        _detalles.Add(SolicitudDetalle.Crear(Id, linea, productoId, cantidad));
    }

    public void SetId(int id) { Id = id; }
}
