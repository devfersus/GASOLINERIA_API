using Almacen.SharedKernel;

namespace Almacen.Domain.Solicitudes;

public sealed class SolicitudHistorial : Entity<int>
{
    public int SolicitudId { get; private set; }
    public EstadoSolicitud Estado { get; private set; }
    public int? UsuarioId  { get; private set; }
    public DateTime Fecha  { get; private set; }

    private SolicitudHistorial() { }

    public static SolicitudHistorial Crear(int solicitudId, EstadoSolicitud estado, int? usuarioId, DateTime fecha)
        => new() { SolicitudId = solicitudId, Estado = estado, UsuarioId = usuarioId, Fecha = fecha };

    public void SetId(int id) { Id = id; }
}
