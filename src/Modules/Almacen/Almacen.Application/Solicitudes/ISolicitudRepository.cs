using Almacen.Domain.Solicitudes;

namespace Almacen.Application.Solicitudes;

public interface ISolicitudRepository
{
    Task<Solicitud?> ObtenerConDetallesAsync(int id, CancellationToken ct);
    Task AgregarAsync(Solicitud s, CancellationToken ct);
}
