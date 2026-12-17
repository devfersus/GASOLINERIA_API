using Almacen.Domain.Salidas;

namespace Almacen.Application.Salidas;

public interface ISalidaRepository
{
    Task<Salida?> ObtenerConDetallesAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Salida>> ListarAsync(DateTime? fecha, CancellationToken ct);
    Task AgregarAsync(Salida s, CancellationToken ct);
}
