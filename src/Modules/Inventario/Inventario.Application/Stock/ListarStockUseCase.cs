using Almacen.Application.Abstractions;
using Almacen.SharedKernel;

namespace Inventario.Application.Stock;

public sealed record ListarStockQuery(
    int Page = 1, int PageSize = 20,
    string? Buscar = null,
    bool? SoloBajosDeStock = null,
    bool? SoloAgotados = null);

public sealed record StockItemDto(
    int ProductoId, string Codigo, string Nombre,
    string UnidadMedida, decimal Stock, decimal StockMinimo,
    bool ControlStock, bool BajoStock,
    string? CategoriaNombre = null);

public sealed class ListarStockUseCase : IUseCase<ListarStockQuery, PagedResult<StockItemDto>>
{
    private readonly IStockQueryService _query;
    public ListarStockUseCase(IStockQueryService query) => _query = query;

    public async Task<Result<PagedResult<StockItemDto>>> ExecuteAsync(
        ListarStockQuery q, CancellationToken ct = default)
    {
        return Result.Ok(await _query.ListarAsync(q, ct));
    }
}
