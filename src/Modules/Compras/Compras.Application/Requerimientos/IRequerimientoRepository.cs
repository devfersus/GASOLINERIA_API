using Compras.Domain.Entities;

namespace Compras.Application.Requerimientos;

public interface IRequerimientoRepository
{
    Task<RequerimientoCompra?> ObtenerConDetallesAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<RequerimientoCompra>> ListarAsync(CancellationToken ct);
    Task AgregarAsync(RequerimientoCompra r, CancellationToken ct);
}
