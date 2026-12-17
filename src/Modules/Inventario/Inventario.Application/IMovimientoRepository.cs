using Inventario.Domain.Entities;

namespace Inventario.Application;

public interface IMovimientoRepository
{
    Task<IReadOnlyList<MovimientoStock>> ListarPorProductoAsync(int productoId, int limite, CancellationToken ct);
    Task<IReadOnlyList<MovimientoStock>> ListarAsync(int? productoId, string? tipo, int page, int pageSize, CancellationToken ct);
    Task<int> ContarAsync(int? productoId, string? tipo, CancellationToken ct);
    Task<IReadOnlyDictionary<int, string>> ObtenerNombresProductosAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
}
