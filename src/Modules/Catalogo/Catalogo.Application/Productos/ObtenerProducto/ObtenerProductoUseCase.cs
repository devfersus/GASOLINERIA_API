using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Catalogo.Domain;

namespace Catalogo.Application.Productos.ObtenerProducto;

public sealed record ObtenerProductoQuery(int Id);

public sealed record ProductoFichaDto(
    int Id, string? Codigo, string Nombre, string? Descripcion,
    decimal Costo, decimal Precio, decimal PrecioMinimo,
    int UnidadMedidaId, string? UnidadMedidaNombre,
    int CategoriaId, string? CategoriaNombre,
    int? SubcategoriaId, int? MarcaId, string AfectacionIgv,
    bool ControlStock, decimal? Stock, decimal? StockMinimo,
    string? RutaImagen, bool Activo,
    IReadOnlyList<MovimientoResumenDto> UltimosMovimientos);

public sealed record MovimientoResumenDto(
    string Tipo, decimal Cantidad, decimal? StockActual,
    DateTime Fecha, string? Comentario);

public interface IProductoFichaQueryService
{
    Task<ProductoFichaDto?> ObtenerAsync(int id, CancellationToken ct);
}

public sealed class ObtenerProductoUseCase : IUseCase<ObtenerProductoQuery, ProductoFichaDto>
{
    private readonly IProductoFichaQueryService _queries;
    public ObtenerProductoUseCase(IProductoFichaQueryService queries) => _queries = queries;

    public async Task<Result<ProductoFichaDto>> ExecuteAsync(ObtenerProductoQuery query, CancellationToken ct = default)
    {
        var dto = await _queries.ObtenerAsync(query.Id, ct);
        return dto is not null
            ? Result<ProductoFichaDto>.Ok(dto)
            : Result<ProductoFichaDto>.Fail(CatalogoErrors.ProductoNoEncontrado(query.Id));
    }
}
