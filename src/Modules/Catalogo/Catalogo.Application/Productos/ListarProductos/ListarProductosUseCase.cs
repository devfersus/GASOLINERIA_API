using Almacen.Application.Abstractions;
using Almacen.SharedKernel;

namespace Catalogo.Application.Productos.ListarProductos;

public sealed record ListarProductosQuery(
    int Page = 1, int PageSize = 50,
    string? Search = null,
    string? Filtro = null,  // todos | control_stock | stock_bajo | agotados | inactivos
    int? CategoriaId = null);

public sealed record ProductoListDto(
    int Id, string? Codigo, string Nombre,
    decimal Costo, decimal Precio, decimal? Stock, decimal? StockMinimo,
    string? UnidadMedida, string? CategoriaNombre,
    bool ControlStock, bool Activo);

public interface IProductoQueryService
{
    Task<PagedResult<ProductoListDto>> ListarAsync(ListarProductosQuery query, CancellationToken ct);
}

public sealed class ListarProductosUseCase : IUseCase<ListarProductosQuery, PagedResult<ProductoListDto>>
{
    private readonly IProductoQueryService _queries;
    public ListarProductosUseCase(IProductoQueryService queries) => _queries = queries;

    public async Task<Result<PagedResult<ProductoListDto>>> ExecuteAsync(
        ListarProductosQuery query, CancellationToken ct = default)
    {
        var result = await _queries.ListarAsync(query, ct);
        return Result<PagedResult<ProductoListDto>>.Ok(result);
    }
}
