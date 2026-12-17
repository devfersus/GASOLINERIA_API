using Almacen.Application.Abstractions;

namespace Inventario.Application.Stock;

public interface IStockQueryService
{
    Task<PagedResult<StockItemDto>> ListarAsync(ListarStockQuery q, CancellationToken ct);
}
